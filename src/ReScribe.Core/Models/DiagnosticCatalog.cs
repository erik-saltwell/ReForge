using System.Collections.Frozen;
using System.Diagnostics.CodeAnalysis;

namespace ReScribe.Core.Models;

/// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='bde1fe54fc2b4e37']/documentation/*" />
public enum DiagnosticFamily
{
    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='b03e7b6a85514be2']/documentation/*" />
    Semantic,
    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='8b0958aa216f4e24']/documentation/*" />
    Policy,
    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='a2f2c2d2ac094981']/documentation/*" />
    Structural,
    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='59999fda0c754b04']/documentation/*" />
    Inheritance,
    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='2a32167487144830']/documentation/*" />
    Operational
}

/// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='da7bda5449934360']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Id"><include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='da7bda5449934360']/documentation/param[@name='Id']/*" /></param>
/// <param name="Family"><include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='da7bda5449934360']/documentation/param[@name='Family']/*" /></param>
/// <param name="Title"><include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='da7bda5449934360']/documentation/param[@name='Title']/*" /></param>
/// <param name="DefaultExitCode"><include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='da7bda5449934360']/documentation/param[@name='DefaultExitCode']/*" /></param>
public sealed record DiagnosticDescriptor(
    string Id,
    DiagnosticFamily Family,
    string Title,
    int DefaultExitCode);

/// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='1d537a0956b8483a']/documentation/*" />
public static class DiagnosticCatalog
{
    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='326d5a40913f408e']/documentation/*" />
    public static DiagnosticDescriptor ContradictedClaim { get; } =
        new("RS1001", DiagnosticFamily.Semantic, "Contradicted behavioral claim", 1);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='9ea4a9d1cc4e4b7a']/documentation/*" />
    public static DiagnosticDescriptor MissingRequiredSection { get; } =
        new("RS2001", DiagnosticFamily.Policy, "Missing required documentation section", 1);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='a13f537115f143a2']/documentation/*" />
    public static DiagnosticDescriptor ProhibitedSectionPresent { get; } =
        new("RS2002", DiagnosticFamily.Policy, "Prohibited documentation section present", 1);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='d8a56543682248dd']/documentation/*" />
    public static DiagnosticDescriptor ObsoleteOrInvalidTag { get; } =
        new("RS2003", DiagnosticFamily.Structural, "Obsolete or invalid managed documentation tag", 1);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='289bbbd42ade4389']/documentation/*" />
    public static DiagnosticDescriptor MalformedXml { get; } =
        new("RS2004", DiagnosticFamily.Structural, "Malformed existing XML documentation block", 1);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='e2acf531a99d4f3d']/documentation/*" />
    public static DiagnosticDescriptor AmbiguousInheritDoc { get; } =
        new("RS2005", DiagnosticFamily.Inheritance, "Ambiguous inheritdoc target", 1);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='47cd3144dda44755']/documentation/*" />
    public static DiagnosticDescriptor UnresolvedInheritDoc { get; } =
        new("RS2006", DiagnosticFamily.Inheritance, "Unresolved inheritdoc target", 1);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='946947759a064918']/documentation/*" />
    public static DiagnosticDescriptor DuplicatePartialSummary { get; } =
        new("RS2007", DiagnosticFamily.Structural, "Duplicate summary across partial type declarations", 1);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='21a88595b5b64156']/documentation/*" />
    public static DiagnosticDescriptor ConfigurationError { get; } =
        new("RS9001", DiagnosticFamily.Operational, "Configuration or invocation error", 2);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='30530a63dcf94ede']/documentation/*" />
    public static DiagnosticDescriptor WorkspaceLoadFailure { get; } =
        new("RS9002", DiagnosticFamily.Operational, "Workspace, restore, or project load failure", 2);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='8ffe858504a24ba1']/documentation/*" />
    public static DiagnosticDescriptor AnalysisOrProviderFailure { get; } =
        new("RS9003", DiagnosticFamily.Operational, "LLM analysis or provider failure", 2);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='6288fd3d283246ef']/documentation/*" />
    public static DiagnosticDescriptor PostEditVerificationFailure { get; } =
        new("RS9004", DiagnosticFamily.Operational, "Post-edit verification gate failure", 2);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='6d93cd3f74634749']/documentation/*" />
    public static IReadOnlyList<DiagnosticDescriptor> All { get; } =
    [
        ContradictedClaim,
        MissingRequiredSection,
        ProhibitedSectionPresent,
        ObsoleteOrInvalidTag,
        MalformedXml,
        AmbiguousInheritDoc,
        UnresolvedInheritDoc,
        DuplicatePartialSummary,
        ConfigurationError,
        WorkspaceLoadFailure,
        AnalysisOrProviderFailure,
        PostEditVerificationFailure
    ];

    private static readonly FrozenDictionary<string, DiagnosticDescriptor> ById =
        All.ToFrozenDictionary(d => d.Id, StringComparer.OrdinalIgnoreCase);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='632ae71722d04f82']/documentation/*" />
    public static bool TryGetById(string id, [NotNullWhen(true)] out DiagnosticDescriptor? descriptor) =>
        ById.TryGetValue(id, out descriptor);

    /// <include file="DiagnosticCatalog.rescribe.xml" path="doc/members/member[@id='c18abda7ff394e3a']/documentation/*" />
    public static bool IsOperational(string id) =>
        ById.TryGetValue(id, out var descriptor) && descriptor.Family == DiagnosticFamily.Operational;
}
