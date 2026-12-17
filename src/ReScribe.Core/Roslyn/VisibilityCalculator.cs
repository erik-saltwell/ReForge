using Microsoft.CodeAnalysis;
using ReScribe.Core.Models;

namespace ReScribe.Core.Roslyn;

/// <include file="VisibilityCalculator.rescribe.xml" path="doc/members/member[@id='f4d5b2dce8834738']/documentation/*" />
public static class VisibilityCalculator
{
    /// <include file="VisibilityCalculator.rescribe.xml" path="doc/members/member[@id='bca24662d5804a7b']/documentation/*" />
    public static VisibilityLevel GetEffectiveVisibility(ISymbol symbol)
    {
        ArgumentNullException.ThrowIfNull(symbol);

        // Explicit interface implementations inherit the effective visibility of the implemented interface(s).
        var explicitInterface = TryGetImplementedInterfaceForExplicitImpl(symbol);
        if (explicitInterface is not null)
        {
            return GetEffectiveVisibility(explicitInterface);
        }

        var mostRestrictive = MapSingleSymbolVisibility(symbol);
        var current = symbol.ContainingType;

        while (current is not null)
        {
            var containerVis = MapSingleSymbolVisibility(current);
            if (containerVis > mostRestrictive)
            {
                mostRestrictive = containerVis;
            }

            if (mostRestrictive == VisibilityLevel.Private)
            {
                break;
            }

            current = current.ContainingType;
        }

        return mostRestrictive;
    }

    /// <include file="VisibilityCalculator.rescribe.xml" path="doc/members/member[@id='43751c6a7eae471c']/documentation/*" />
    public static bool MeetsMinimumVisibility(ISymbol symbol, VisibilityLevel minVisibility) =>
        GetEffectiveVisibility(symbol) <= minVisibility;

    private static VisibilityLevel MapSingleSymbolVisibility(ISymbol symbol)
    {
        if (symbol is INamedTypeSymbol { IsFileLocal: true })
        {
            return VisibilityLevel.Private;
        }

        return symbol.DeclaredAccessibility switch
        {
            Accessibility.Public => VisibilityLevel.Public,
            Accessibility.Protected => VisibilityLevel.Public,
            Accessibility.ProtectedOrInternal => VisibilityLevel.Public,
            Accessibility.Internal => VisibilityLevel.Internal,
            Accessibility.ProtectedAndInternal => VisibilityLevel.Internal,
            Accessibility.Private => VisibilityLevel.Private,
            Accessibility.NotApplicable => VisibilityLevel.Private,
            _ => VisibilityLevel.Private
        };
    }

    private static INamedTypeSymbol? TryGetImplementedInterfaceForExplicitImpl(ISymbol symbol)
    {
        IEnumerable<ISymbol>? explicitImpls = symbol switch
        {
            IMethodSymbol { ExplicitInterfaceImplementations.Length: > 0 } m => m.ExplicitInterfaceImplementations,
            IPropertySymbol { ExplicitInterfaceImplementations.Length: > 0 } p => p.ExplicitInterfaceImplementations,
            IEventSymbol { ExplicitInterfaceImplementations.Length: > 0 } e => e.ExplicitInterfaceImplementations,
            _ => null
        };

        if (explicitImpls is null)
        {
            return null;
        }

        // If a member explicitly implements multiple interface members, choose the most visible interface.
        INamedTypeSymbol? best = null;
        VisibilityLevel bestVis = VisibilityLevel.Private;

        foreach (var impl in explicitImpls)
        {
            if (impl.ContainingType is not { } iface)
            {
                continue;
            }

            var vis = GetEffectiveVisibility(iface);
            if (best is null || vis < bestVis)
            {
                best = iface;
                bestVis = vis;
            }
        }

        return best;
    }
}
