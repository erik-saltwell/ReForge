using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace ReScribe.Core.Models;

/// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='7101b2f178fb4b1c']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="ElementId"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='7101b2f178fb4b1c']/documentation/param[@name='ElementId']/*" /></param>
/// <param name="Section"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='7101b2f178fb4b1c']/documentation/param[@name='Section']/*" /></param>
/// <param name="TargetName"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='7101b2f178fb4b1c']/documentation/param[@name='TargetName']/*" /></param>
/// <param name="Span"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='7101b2f178fb4b1c']/documentation/param[@name='Span']/*" /></param>
/// <param name="RawXml"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='7101b2f178fb4b1c']/documentation/param[@name='RawXml']/*" /></param>
/// <param name="ContentHash"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='7101b2f178fb4b1c']/documentation/param[@name='ContentHash']/*" /></param>
public sealed record ManagedDocElement(
    string ElementId,
    DocSection Section,
    string? TargetName,
    TextSpan Span,
    string RawXml,
    string ContentHash);

/// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='15f38d79100c479e']/documentation/*" />
public enum StructuralFindingKind
{
    /// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='dd43da3610fc4dfa']/documentation/*" />
    MissingRequiredSection,
    /// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='68c5964111ab404d']/documentation/*" />
    ProhibitedSectionPresent,
    /// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='4900a7306059410b']/documentation/*" />
    ObsoleteTag,
    /// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='a947d8e0f0664c99']/documentation/*" />
    MalformedXml,
    /// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='ad6fff2c16504f2e']/documentation/*" />
    AmbiguousInheritDoc,
    /// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='19b73fe7c74b45da']/documentation/*" />
    UnresolvedInheritDoc,
    /// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='adc10e5bd5c94815']/documentation/*" />
    DuplicatePartialSummary
}

/// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='ca7f6d235a2744f0']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="DiagnosticId"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='ca7f6d235a2744f0']/documentation/param[@name='DiagnosticId']/*" /></param>
/// <param name="Kind"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='ca7f6d235a2744f0']/documentation/param[@name='Kind']/*" /></param>
/// <param name="Section"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='ca7f6d235a2744f0']/documentation/param[@name='Section']/*" /></param>
/// <param name="TargetName"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='ca7f6d235a2744f0']/documentation/param[@name='TargetName']/*" /></param>
/// <param name="ElementId"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='ca7f6d235a2744f0']/documentation/param[@name='ElementId']/*" /></param>
/// <param name="Message"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='ca7f6d235a2744f0']/documentation/param[@name='Message']/*" /></param>
/// <param name="Location"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='ca7f6d235a2744f0']/documentation/param[@name='Location']/*" /></param>
public sealed record StructuralFinding(
    string DiagnosticId,
    StructuralFindingKind Kind,
    DocSection? Section,
    string? TargetName,
    string? ElementId,
    string Message,
    LinePositionSpan Location);

/// <include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="DocId"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='DocId']/*" /></param>
/// <param name="FilePath"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='FilePath']/*" /></param>
/// <param name="DocumentId"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='DocumentId']/*" /></param>
/// <param name="DeclarationNode"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='DeclarationNode']/*" /></param>
/// <param name="Symbol"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='Symbol']/*" /></param>
/// <param name="Location"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='Location']/*" /></param>
/// <param name="EffectiveConfig"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='EffectiveConfig']/*" /></param>
/// <param name="ManagedElements"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='ManagedElements']/*" /></param>
/// <param name="StructuralFindings"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='StructuralFindings']/*" /></param>
/// <param name="HasMalformedXml"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='HasMalformedXml']/*" /></param>
/// <param name="HasIncludeDirective"><include file="RoslynModels.rescribe.xml" path="doc/members/member[@id='6077ab38c9c946a9']/documentation/param[@name='HasIncludeDirective']/*" /></param>
public sealed record TargetMember(
    string DocId,
    string FilePath,
    DocumentId DocumentId,
    SyntaxNode DeclarationNode,
    ISymbol Symbol,
    LinePositionSpan Location,
    ResolvedFileConfig EffectiveConfig,
    IReadOnlyList<ManagedDocElement> ManagedElements,
    IReadOnlyList<StructuralFinding> StructuralFindings,
    bool HasMalformedXml,
    bool HasIncludeDirective);
