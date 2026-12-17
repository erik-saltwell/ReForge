using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace ReScribe.Core.Roslyn;

/// <include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='e2ecba3222c64231']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="SummaryApplicable"><include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='e2ecba3222c64231']/documentation/param[@name='SummaryApplicable']/*" /></param>
/// <param name="ExpectedParams"><include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='e2ecba3222c64231']/documentation/param[@name='ExpectedParams']/*" /></param>
/// <param name="ExpectedTypeParams"><include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='e2ecba3222c64231']/documentation/param[@name='ExpectedTypeParams']/*" /></param>
/// <param name="ReturnsRequiredWhenPolicyRequired"><include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='e2ecba3222c64231']/documentation/param[@name='ReturnsRequiredWhenPolicyRequired']/*" /></param>
/// <param name="ReturnsAllowed"><include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='e2ecba3222c64231']/documentation/param[@name='ReturnsAllowed']/*" /></param>
/// <param name="ValueApplicable"><include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='e2ecba3222c64231']/documentation/param[@name='ValueApplicable']/*" /></param>
public sealed record MemberApplicability(
    bool SummaryApplicable,
    IReadOnlyList<string> ExpectedParams,
    IReadOnlyList<string> ExpectedTypeParams,
    bool ReturnsRequiredWhenPolicyRequired,
    bool ReturnsAllowed,
    bool ValueApplicable);

/// <include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='cb3ba3de97bd4764']/documentation/*" />
public static class ApplicabilityAnalyzer
{
    /// <include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='a107deab7399439d']/documentation/*" />
    public static MemberApplicability Analyze(ISymbol symbol, SyntaxNode? declarationNode = null)
    {
        ArgumentNullException.ThrowIfNull(symbol);

        switch (symbol)
        {
            case INamedTypeSymbol namedType when namedType.TypeKind == TypeKind.Delegate:
            {
                var invoke = namedType.DelegateInvokeMethod;
                var expectedParams = invoke is not null
                    ? invoke.Parameters.Select(p => p.Name).ToList()
                    : (IReadOnlyList<string>)[];
                var expectedTypeParams = namedType.TypeParameters.Select(tp => tp.Name).ToList();
                var returnsAllowed = invoke is not null && !invoke.ReturnsVoid;
                var returnsRequired = returnsAllowed && !IsBareTaskOrValueTask(invoke!.ReturnType);

                return new MemberApplicability(
                    SummaryApplicable: true,
                    ExpectedParams: expectedParams,
                    ExpectedTypeParams: expectedTypeParams,
                    ReturnsRequiredWhenPolicyRequired: returnsRequired,
                    ReturnsAllowed: returnsAllowed,
                    ValueApplicable: false);
            }

            case INamedTypeSymbol namedType:
            {
                var expectedParams = ExtractPrimaryConstructorParams(namedType, declarationNode);
                var expectedTypeParams = namedType.TypeParameters.Select(tp => tp.Name).ToList();

                return new MemberApplicability(
                    SummaryApplicable: true,
                    ExpectedParams: expectedParams,
                    ExpectedTypeParams: expectedTypeParams,
                    ReturnsRequiredWhenPolicyRequired: false,
                    ReturnsAllowed: false,
                    ValueApplicable: false);
            }

            case IMethodSymbol method:
            {
                var isCtorOrFinalizer = method.MethodKind is
                    MethodKind.Constructor or
                    MethodKind.StaticConstructor or
                    MethodKind.Destructor;

                var expectedParams = method.Parameters.Select(p => p.Name).ToList();
                var expectedTypeParams = isCtorOrFinalizer
                    ? (IReadOnlyList<string>)[]
                    : method.TypeParameters.Select(tp => tp.Name).ToList();

                var returnsAllowed = !isCtorOrFinalizer && !method.ReturnsVoid;
                var returnsRequired = returnsAllowed && !IsBareTaskOrValueTask(method.ReturnType);

                return new MemberApplicability(
                    SummaryApplicable: true,
                    ExpectedParams: expectedParams,
                    ExpectedTypeParams: expectedTypeParams,
                    ReturnsRequiredWhenPolicyRequired: returnsRequired,
                    ReturnsAllowed: returnsAllowed,
                    ValueApplicable: false);
            }

            case IPropertySymbol property:
            {
                var expectedParams = property.IsIndexer
                    ? property.Parameters.Select(p => p.Name).ToList()
                    : (IReadOnlyList<string>)[];

                return new MemberApplicability(
                    SummaryApplicable: true,
                    ExpectedParams: expectedParams,
                    ExpectedTypeParams: [],
                    ReturnsRequiredWhenPolicyRequired: false,
                    ReturnsAllowed: false,
                    ValueApplicable: true);
            }

            case IFieldSymbol:
            case IEventSymbol:
            default:
                return new MemberApplicability(
                    SummaryApplicable: true,
                    ExpectedParams: [],
                    ExpectedTypeParams: [],
                    ReturnsRequiredWhenPolicyRequired: false,
                    ReturnsAllowed: false,
                    ValueApplicable: false);
        }
    }

    /// <include file="ApplicabilityAnalyzer.rescribe.xml" path="doc/members/member[@id='1998dc09a0024b6b']/documentation/*" />
    public static bool IsBareTaskOrValueTask(ITypeSymbol? returnType)
    {
        if (returnType is not INamedTypeSymbol named || named.IsGenericType)
        {
            return false;
        }

        return named.Name is "Task" or "ValueTask" &&
               named.ContainingNamespace?.ToDisplayString() == "System.Threading.Tasks";
    }

    private static IReadOnlyList<string> ExtractPrimaryConstructorParams(
        INamedTypeSymbol namedType,
        SyntaxNode? declarationNode)
    {
        // Prefer the specific declaration's ParameterList if available.
        if (declarationNode is TypeDeclarationSyntax { ParameterList: { Parameters.Count: > 0 } paramList })
        {
            return paramList.Parameters.Select(p => p.Identifier.ValueText).ToList();
        }

        // For partial types where another declaration carries the primary constructor parameter list,
        // inspect the type's declaring syntax references.
        foreach (var syntaxRef in namedType.DeclaringSyntaxReferences)
        {
            if (syntaxRef.GetSyntax() is TypeDeclarationSyntax { ParameterList: { Parameters.Count: > 0 } otherList })
            {
                return otherList.Parameters.Select(p => p.Identifier.ValueText).ToList();
            }
        }

        return [];
    }
}
