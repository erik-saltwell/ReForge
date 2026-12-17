namespace ReScribe.Core.Models;

/// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='f2ac7e1b747d467f']/documentation/*" />
public enum FindingKind
{
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='012f97fba7e443fc']/documentation/*" />
    ContractConflict,
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='fe70a4c1e656434a']/documentation/*" />
    Structural,
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='4ac6143f5666450e']/documentation/*" />
    Policy
}

/// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='91bfa876d8fd4df3']/documentation/*" />
public enum ReviewRecommendation
{
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='dea6e2c7ae9e48e9']/documentation/*" />
    LikelyIntentionalChange,
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='c04f3fc984f04e0f']/documentation/*" />
    LikelyDefect,
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e5c331322e764d70']/documentation/*" />
    Uncertain
}

/// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='113588544da145d5']/documentation/*" />
public enum AppliedEditAction
{
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e89472ef2a044b14']/documentation/*" />
    Added,
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='724ef7b33c434c3f']/documentation/*" />
    Updated,
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='039d4e9b7ef84848']/documentation/*" />
    Removed,
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='ee3e695e63b24b33']/documentation/*" />
    InheritDoc
}

/// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='d825857e10e24e18']/documentation/*" />
public enum AppliedEditCategory
{
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='a9bbf5264cb54999']/documentation/*" />
    Safe,
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='b5ea07cb44924172']/documentation/*" />
    Unsafe
}

/// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="DiagnosticId"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='DiagnosticId']/*" /></param>
/// <param name="FindingId"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='FindingId']/*" /></param>
/// <param name="Kind"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='Kind']/*" /></param>
/// <param name="File"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='File']/*" /></param>
/// <param name="Line"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='Line']/*" /></param>
/// <param name="Column"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='Column']/*" /></param>
/// <param name="Member"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='Member']/*" /></param>
/// <param name="Section"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='Section']/*" /></param>
/// <param name="Message"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='Message']/*" /></param>
/// <param name="Claim"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='Claim']/*" /></param>
/// <param name="ObservedBehavior"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='ObservedBehavior']/*" /></param>
/// <param name="Evidence"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='Evidence']/*" /></param>
/// <param name="Recommendation"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='e9d95a933e4f4fc5']/documentation/param[@name='Recommendation']/*" /></param>
public sealed record FindingItem(
    string DiagnosticId,
    string? FindingId,
    FindingKind Kind,
    string File,
    int Line,
    int Column,
    string Member,
    string? Section,
    string Message,
    string? Claim = null,
    string? ObservedBehavior = null,
    string? Evidence = null,
    ReviewRecommendation? Recommendation = null)
{
    public string? SidecarFile { get; init; }
    public int? SidecarLine { get; init; }
}

/// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='bf493c21d4584dff']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="File"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='bf493c21d4584dff']/documentation/param[@name='File']/*" /></param>
/// <param name="Member"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='bf493c21d4584dff']/documentation/param[@name='Member']/*" /></param>
/// <param name="Section"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='bf493c21d4584dff']/documentation/param[@name='Section']/*" /></param>
/// <param name="Action"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='bf493c21d4584dff']/documentation/param[@name='Action']/*" /></param>
/// <param name="Category"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='bf493c21d4584dff']/documentation/param[@name='Category']/*" /></param>
public sealed record AppliedEdit(
    string File,
    string Member,
    string Section,
    AppliedEditAction Action,
    AppliedEditCategory Category);

/// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='461154264f6542d0']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="DiagnosticId"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='461154264f6542d0']/documentation/param[@name='DiagnosticId']/*" /></param>
/// <param name="File"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='461154264f6542d0']/documentation/param[@name='File']/*" /></param>
/// <param name="Member"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='461154264f6542d0']/documentation/param[@name='Member']/*" /></param>
/// <param name="Message"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='461154264f6542d0']/documentation/param[@name='Message']/*" /></param>
public sealed record OperationalError(
    string DiagnosticId,
    string? File,
    string? Member,
    string Message);

/// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='376730e6d2ad4211']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="FilesChecked"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='376730e6d2ad4211']/documentation/param[@name='FilesChecked']/*" /></param>
/// <param name="MembersAnalyzed"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='376730e6d2ad4211']/documentation/param[@name='MembersAnalyzed']/*" /></param>
/// <param name="CacheHits"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='376730e6d2ad4211']/documentation/param[@name='CacheHits']/*" /></param>
/// <param name="AppliedSafe"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='376730e6d2ad4211']/documentation/param[@name='AppliedSafe']/*" /></param>
/// <param name="AppliedUnsafe"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='376730e6d2ad4211']/documentation/param[@name='AppliedUnsafe']/*" /></param>
/// <param name="ReviewRequired"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='376730e6d2ad4211']/documentation/param[@name='ReviewRequired']/*" /></param>
/// <param name="FindingsTotal"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='376730e6d2ad4211']/documentation/param[@name='FindingsTotal']/*" /></param>
/// <param name="ErrorsTotal"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='376730e6d2ad4211']/documentation/param[@name='ErrorsTotal']/*" /></param>
public sealed record RunSummary(
    int FilesChecked,
    int MembersAnalyzed,
    int CacheHits,
    int AppliedSafe,
    int AppliedUnsafe,
    int ReviewRequired,
    int FindingsTotal,
    int ErrorsTotal);

/// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='64508c63de784368']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="SchemaVersion"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='64508c63de784368']/documentation/param[@name='SchemaVersion']/*" /></param>
/// <param name="Command"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='64508c63de784368']/documentation/param[@name='Command']/*" /></param>
/// <param name="Complete"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='64508c63de784368']/documentation/param[@name='Complete']/*" /></param>
/// <param name="Summary"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='64508c63de784368']/documentation/param[@name='Summary']/*" /></param>
/// <param name="Findings"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='64508c63de784368']/documentation/param[@name='Findings']/*" /></param>
/// <param name="Applied"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='64508c63de784368']/documentation/param[@name='Applied']/*" /></param>
/// <param name="Errors"><include file="ReportModels.rescribe.xml" path="doc/members/member[@id='64508c63de784368']/documentation/param[@name='Errors']/*" /></param>
public sealed record RunReport(
    int SchemaVersion,
    string Command,
    bool Complete,
    RunSummary Summary,
    IReadOnlyList<FindingItem> Findings,
    IReadOnlyList<AppliedEdit> Applied,
    IReadOnlyList<OperationalError> Errors)
{
    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='123dc9a321054a00']/documentation/*" />
    public IReadOnlyList<string> WrittenFiles { get; init; } = [];
    public const int CurrentSchemaVersion = 1;

    /// <include file="ReportModels.rescribe.xml" path="doc/members/member[@id='4da4d958acc54289']/documentation/*" />
    public int ComputeExitCode(bool exitZero = false)
    {
        if (!Complete || Errors.Count > 0 || Summary.ErrorsTotal > 0)
        {
            return 2;
        }

        if (Findings.Count > 0 || Summary.FindingsTotal > 0)
        {
            return exitZero ? 0 : 1;
        }

        return 0;
    }
}
