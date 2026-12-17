using ReScribe.Core.Editing;
using ReScribe.Core.Models;

namespace ReScribe.Core.Pipeline;

/// <include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='09071fee5a9041f4']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="ApprovedEdits"><include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='09071fee5a9041f4']/documentation/param[@name='ApprovedEdits']/*" /></param>
/// <param name="Findings"><include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='09071fee5a9041f4']/documentation/param[@name='Findings']/*" /></param>
/// <param name="FromCache"><include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='09071fee5a9041f4']/documentation/param[@name='FromCache']/*" /></param>
/// <param name="SatisfiedMissingSections"><include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='09071fee5a9041f4']/documentation/param[@name='SatisfiedMissingSections']/*" /></param>
public sealed record MemberSemanticResult(
    IReadOnlyList<ApprovedSpanEdit> ApprovedEdits,
    IReadOnlyList<FindingItem> Findings,
    bool FromCache,
    IReadOnlySet<DocSection>? SatisfiedMissingSections = null);

/// <include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='ac3b4c844ed44912']/documentation/*" />
public interface IMemberSemanticAnalyzer
{
    /// <include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='c6d893ac359647b0']/documentation/*" />
    Task<MemberSemanticResult> AnalyzeAsync(
        TargetMember member,
        ContextPacket packet,
        MemberHashes hashes,
        bool allowUnsafe,
        CancellationToken cancellationToken = default);
}

/// <include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='4ac3cf1536244c4b']/documentation/*" />
public sealed class NoOpMemberSemanticAnalyzer : IMemberSemanticAnalyzer
{
    /// <include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='42fe8c82879a445f']/documentation/*" />
    public static NoOpMemberSemanticAnalyzer Instance { get; } = new();

    /// <include file="IMemberSemanticAnalyzer.rescribe.xml" path="doc/members/member[@id='86b5e88c5f924ebe']/documentation/*" />
    public Task<MemberSemanticResult> AnalyzeAsync(
        TargetMember member,
        ContextPacket packet,
        MemberHashes hashes,
        bool allowUnsafe,
        CancellationToken cancellationToken = default) =>
        Task.FromResult(new MemberSemanticResult([], [], FromCache: false));
}
