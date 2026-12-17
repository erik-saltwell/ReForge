using Microsoft.CodeAnalysis.Text;
using ReScribe.Core.Models;

namespace ReScribe.Core.Editing;

/// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='2e864f5ef9b842b5']/documentation/*" />
public enum DocEditOperation
{
    /// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='4f60a4f9d6374762']/documentation/*" />
    AddSection,
    /// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='58fdd5503ed24866']/documentation/*" />
    UpdateSection,
    /// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='c93b085e6cbb4f96']/documentation/*" />
    RemoveSection,
    /// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='fd13299cc37d4fd6']/documentation/*" />
    InsertInheritDoc
}

/// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="MemberDocId"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/param[@name='MemberDocId']/*" /></param>
/// <param name="Operation"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/param[@name='Operation']/*" /></param>
/// <param name="Section"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/param[@name='Section']/*" /></param>
/// <param name="TargetName"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/param[@name='TargetName']/*" /></param>
/// <param name="TargetElementId"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/param[@name='TargetElementId']/*" /></param>
/// <param name="ExplicitTargetSpan"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/param[@name='ExplicitTargetSpan']/*" /></param>
/// <param name="XmlContent"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/param[@name='XmlContent']/*" /></param>
/// <param name="Category"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/param[@name='Category']/*" /></param>
/// <param name="Reason"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='feab6524d33a4929']/documentation/param[@name='Reason']/*" /></param>
public sealed record ApprovedSpanEdit(
    string MemberDocId,
    DocEditOperation Operation,
    DocSection? Section,
    string? TargetName = null,
    string? TargetElementId = null,
    TextSpan? ExplicitTargetSpan = null,
    string? XmlContent = null,
    AppliedEditCategory Category = AppliedEditCategory.Safe,
    string? Reason = null);

/// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='33cd36522dac42c2']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Passed"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='33cd36522dac42c2']/documentation/param[@name='Passed']/*" /></param>
/// <param name="UntouchedSpansByteIdentical"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='33cd36522dac42c2']/documentation/param[@name='UntouchedSpansByteIdentical']/*" /></param>
/// <param name="ExecutableTokensAndDirectivesIdentical"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='33cd36522dac42c2']/documentation/param[@name='ExecutableTokensAndDirectivesIdentical']/*" /></param>
/// <param name="ZeroNewDiagnostics"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='33cd36522dac42c2']/documentation/param[@name='ZeroNewDiagnostics']/*" /></param>
/// <param name="Errors"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='33cd36522dac42c2']/documentation/param[@name='Errors']/*" /></param>
public sealed record PostEditGateResult(
    bool Passed,
    bool UntouchedSpansByteIdentical,
    bool ExecutableTokensAndDirectivesIdentical,
    bool ZeroNewDiagnostics,
    IReadOnlyList<string> Errors);

/// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='6d3b8e42988f4eb1']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="OriginalText"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='6d3b8e42988f4eb1']/documentation/param[@name='OriginalText']/*" /></param>
/// <param name="UpdatedText"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='6d3b8e42988f4eb1']/documentation/param[@name='UpdatedText']/*" /></param>
/// <param name="AppliedChanges"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='6d3b8e42988f4eb1']/documentation/param[@name='AppliedChanges']/*" /></param>
/// <param name="ProtectedSpans"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='6d3b8e42988f4eb1']/documentation/param[@name='ProtectedSpans']/*" /></param>
/// <param name="AppliedEdits"><include file="EditModels.rescribe.xml" path="doc/members/member[@id='6d3b8e42988f4eb1']/documentation/param[@name='AppliedEdits']/*" /></param>
public sealed record SplicePlanResult(
    SourceText OriginalText,
    SourceText UpdatedText,
    IReadOnlyList<TextChange> AppliedChanges,
    IReadOnlyList<TextSpan> ProtectedSpans,
    IReadOnlyList<AppliedEdit> AppliedEdits);

/// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='2dc4660fa8f34b0a']/documentation/*" />
public sealed class PostEditVerificationException : Exception
{
    /// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='98b528e6068541cc']/documentation/*" />
    public PostEditVerificationException(string filePath, IReadOnlyList<string> gateErrors)
        : base($"Post-edit verification gate failed for '{filePath}': {string.Join("; ", gateErrors)}")
    {
        FilePath = filePath;
        GateErrors = gateErrors;
    }

    /// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='14d9857dfb9e419e']/documentation/*" />
    public string DiagnosticId => DiagnosticCatalog.PostEditVerificationFailure.Id;

    /// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='b819f98ffb79409a']/documentation/*" />
    public string FilePath { get; }

    /// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='baefe0ec1a464420']/documentation/*" />
    public IReadOnlyList<string> GateErrors { get; }

    /// <include file="EditModels.rescribe.xml" path="doc/members/member[@id='e762e2862c7a4f5d']/documentation/*" />
    public OperationalError ToOperationalError() =>
        new(DiagnosticId, FilePath, Member: null, Message: Message);
}
