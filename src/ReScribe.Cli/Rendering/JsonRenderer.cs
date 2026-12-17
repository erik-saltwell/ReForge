using System.Text.Json;
using System.Text.Json.Serialization;
using ReScribe.Core.Config;
using ReScribe.Core.Models;
using ReScribe.Core.Pipeline;

namespace ReScribe.Cli.Rendering;

/// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='53326b7bc7cb4932']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="FilesChecked"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='53326b7bc7cb4932']/documentation/param[@name='FilesChecked']/*" /></param>
/// <param name="MembersAnalyzed"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='53326b7bc7cb4932']/documentation/param[@name='MembersAnalyzed']/*" /></param>
/// <param name="CacheHits"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='53326b7bc7cb4932']/documentation/param[@name='CacheHits']/*" /></param>
/// <param name="AppliedSafe"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='53326b7bc7cb4932']/documentation/param[@name='AppliedSafe']/*" /></param>
/// <param name="AppliedUnsafe"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='53326b7bc7cb4932']/documentation/param[@name='AppliedUnsafe']/*" /></param>
/// <param name="ReviewRequired"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='53326b7bc7cb4932']/documentation/param[@name='ReviewRequired']/*" /></param>
/// <param name="FindingsTotal"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='53326b7bc7cb4932']/documentation/param[@name='FindingsTotal']/*" /></param>
/// <param name="ErrorsTotal"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='53326b7bc7cb4932']/documentation/param[@name='ErrorsTotal']/*" /></param>
public sealed record JsonRunSummaryDto(
    [property: JsonPropertyName("files_checked")] int FilesChecked,
    [property: JsonPropertyName("members_analyzed")] int MembersAnalyzed,
    [property: JsonPropertyName("cache_hits")] int CacheHits,
    [property: JsonPropertyName("applied_safe")] int AppliedSafe,
    [property: JsonPropertyName("applied_unsafe")] int AppliedUnsafe,
    [property: JsonPropertyName("review_required")] int ReviewRequired,
    [property: JsonPropertyName("findings_total")] int FindingsTotal,
    [property: JsonPropertyName("errors_total")] int ErrorsTotal);

/// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="DiagnosticId"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='DiagnosticId']/*" /></param>
/// <param name="FindingId"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='FindingId']/*" /></param>
/// <param name="Kind"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='Kind']/*" /></param>
/// <param name="File"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='File']/*" /></param>
/// <param name="Line"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='Line']/*" /></param>
/// <param name="Column"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='Column']/*" /></param>
/// <param name="Member"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='Member']/*" /></param>
/// <param name="Section"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='Section']/*" /></param>
/// <param name="Message"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='Message']/*" /></param>
/// <param name="Claim"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='Claim']/*" /></param>
/// <param name="ObservedBehavior"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='ObservedBehavior']/*" /></param>
/// <param name="Evidence"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='Evidence']/*" /></param>
/// <param name="Recommendation"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='292c616098ea49a8']/documentation/param[@name='Recommendation']/*" /></param>
public sealed record JsonFindingDto(
    [property: JsonPropertyName("diagnostic_id")] string DiagnosticId,
    [property: JsonPropertyName("finding_id")] string? FindingId,
    [property: JsonPropertyName("kind")] string Kind,
    [property: JsonPropertyName("file")] string File,
    [property: JsonPropertyName("line")] int Line,
    [property: JsonPropertyName("column")] int Column,
    [property: JsonPropertyName("member")] string Member,
    [property: JsonPropertyName("section")] string? Section,
    [property: JsonPropertyName("message")] string Message,
    [property: JsonPropertyName("claim")] string? Claim,
    [property: JsonPropertyName("observed_behavior")] string? ObservedBehavior,
    [property: JsonPropertyName("evidence")] string? Evidence,
    [property: JsonPropertyName("recommendation")] string? Recommendation)
{
    [JsonPropertyName("sidecar_file"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? SidecarFile { get; init; }

    [JsonPropertyName("sidecar_line"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? SidecarLine { get; init; }
}

/// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='a842091b429b4e2c']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="File"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='a842091b429b4e2c']/documentation/param[@name='File']/*" /></param>
/// <param name="Member"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='a842091b429b4e2c']/documentation/param[@name='Member']/*" /></param>
/// <param name="Section"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='a842091b429b4e2c']/documentation/param[@name='Section']/*" /></param>
/// <param name="Action"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='a842091b429b4e2c']/documentation/param[@name='Action']/*" /></param>
/// <param name="Category"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='a842091b429b4e2c']/documentation/param[@name='Category']/*" /></param>
public sealed record JsonAppliedEditDto(
    [property: JsonPropertyName("file")] string File,
    [property: JsonPropertyName("member")] string Member,
    [property: JsonPropertyName("section")] string Section,
    [property: JsonPropertyName("action")] string Action,
    [property: JsonPropertyName("category")] string Category);

/// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='82ff9550e9914fd9']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="DiagnosticId"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='82ff9550e9914fd9']/documentation/param[@name='DiagnosticId']/*" /></param>
/// <param name="File"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='82ff9550e9914fd9']/documentation/param[@name='File']/*" /></param>
/// <param name="Member"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='82ff9550e9914fd9']/documentation/param[@name='Member']/*" /></param>
/// <param name="Message"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='82ff9550e9914fd9']/documentation/param[@name='Message']/*" /></param>
public sealed record JsonOperationalErrorDto(
    [property: JsonPropertyName("diagnostic_id")] string DiagnosticId,
    [property: JsonPropertyName("file")] string? File,
    [property: JsonPropertyName("member")] string? Member,
    [property: JsonPropertyName("message")] string Message);

/// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='ca54418f3cac41bf']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="SchemaVersion"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='ca54418f3cac41bf']/documentation/param[@name='SchemaVersion']/*" /></param>
/// <param name="Command"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='ca54418f3cac41bf']/documentation/param[@name='Command']/*" /></param>
/// <param name="Complete"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='ca54418f3cac41bf']/documentation/param[@name='Complete']/*" /></param>
/// <param name="Summary"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='ca54418f3cac41bf']/documentation/param[@name='Summary']/*" /></param>
/// <param name="Findings"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='ca54418f3cac41bf']/documentation/param[@name='Findings']/*" /></param>
/// <param name="Applied"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='ca54418f3cac41bf']/documentation/param[@name='Applied']/*" /></param>
/// <param name="Errors"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='ca54418f3cac41bf']/documentation/param[@name='Errors']/*" /></param>
public sealed record JsonRunReportEnvelopeDto(
    [property: JsonPropertyName("schema_version")] int SchemaVersion,
    [property: JsonPropertyName("command")] string Command,
    [property: JsonPropertyName("complete")] bool Complete,
    [property: JsonPropertyName("summary")] JsonRunSummaryDto Summary,
    [property: JsonPropertyName("findings")] JsonFindingDto[] Findings,
    [property: JsonPropertyName("applied")] JsonAppliedEditDto[] Applied,
    [property: JsonPropertyName("errors")] JsonOperationalErrorDto[] Errors)
{
    [JsonPropertyName("written_files"), JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string[]? WrittenFiles { get; init; }
}

/// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="SchemaVersion"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='SchemaVersion']/*" /></param>
/// <param name="CacheDir"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='CacheDir']/*" /></param>
/// <param name="CacheExists"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='CacheExists']/*" /></param>
/// <param name="TotalRuns"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='TotalRuns']/*" /></param>
/// <param name="MembersEvaluated"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='MembersEvaluated']/*" /></param>
/// <param name="CacheHits"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='CacheHits']/*" /></param>
/// <param name="CacheHitRate"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='CacheHitRate']/*" /></param>
/// <param name="TotalReviewItems"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='TotalReviewItems']/*" /></param>
/// <param name="AvgReviewItemsPerRun"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='AvgReviewItemsPerRun']/*" /></param>
/// <param name="AffirmationsAccepted"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='AffirmationsAccepted']/*" /></param>
/// <param name="GeneratedDocsTracked"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='GeneratedDocsTracked']/*" /></param>
/// <param name="ManuallyEditedWithoutCodeChange"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='ManuallyEditedWithoutCodeChange']/*" /></param>
/// <param name="ManualEditRate"><include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='71d54873b4064aeb']/documentation/param[@name='ManualEditRate']/*" /></param>
public sealed record JsonStatsReportDto(
    [property: JsonPropertyName("schema_version")] int SchemaVersion,
    [property: JsonPropertyName("cache_dir")] string CacheDir,
    [property: JsonPropertyName("cache_exists")] bool CacheExists,
    [property: JsonPropertyName("total_runs")] long TotalRuns,
    [property: JsonPropertyName("members_evaluated")] long MembersEvaluated,
    [property: JsonPropertyName("cache_hits")] long CacheHits,
    [property: JsonPropertyName("cache_hit_rate")] double CacheHitRate,
    [property: JsonPropertyName("total_review_items")] long TotalReviewItems,
    [property: JsonPropertyName("avg_review_items_per_run")] double AvgReviewItemsPerRun,
    [property: JsonPropertyName("affirmations_accepted")] long AffirmationsAccepted,
    [property: JsonPropertyName("generated_docs_tracked")] long GeneratedDocsTracked,
    [property: JsonPropertyName("manually_edited_without_code_change")] long ManuallyEditedWithoutCodeChange,
    [property: JsonPropertyName("manual_edit_rate")] double ManualEditRate);

/// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='4f09e33373f54c1f']/documentation/*" />
[JsonSourceGenerationOptions(
    WriteIndented = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.Never)]
[JsonSerializable(typeof(JsonRunReportEnvelopeDto))]
[JsonSerializable(typeof(JsonStatsReportDto))]
public partial class RescribeJsonContext : JsonSerializerContext;

/// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='c09f427efdd64cdd']/documentation/*" />
public static class JsonRenderer
{
    /// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='710f4a2d363941a4']/documentation/*" />
    public static void RenderRunReport(TextWriter stdout, RunReport report, string? workingDirectory)
    {
        var dto = ToDto(report, workingDirectory);
        var json = JsonSerializer.Serialize(dto, RescribeJsonContext.Default.JsonRunReportEnvelopeDto);
        stdout.WriteLine(json);
    }

    /// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='1106a74d93c44b8b']/documentation/*" />
    public static void RenderOperationalError(TextWriter stdout, string commandName, OperationalError error)
    {
        var report = new RunReport(
            SchemaVersion: RunReport.CurrentSchemaVersion,
            Command: commandName,
            Complete: false,
            Summary: new RunSummary(0, 0, 0, 0, 0, 0, 0, 1),
            Findings: [],
            Applied: [],
            Errors: [error]);

        RenderRunReport(stdout, report, workingDirectory: null);
    }

    /// <include file="JsonRenderer.rescribe.xml" path="doc/members/member[@id='cedf4ff9c758456d']/documentation/*" />
    public static void RenderStats(TextWriter stdout, StatsRunResult result, string? workingDirectory)
    {
        var displayCache = workingDirectory is not null
            ? ConfigParsingHelpers.FormatDisplayPath(result.CacheDirectory, workingDirectory)
            : result.CacheDirectory;

        var s = result.Stats;
        var dto = new JsonStatsReportDto(
            SchemaVersion: RunReport.CurrentSchemaVersion,
            CacheDir: displayCache,
            CacheExists: result.CacheExisted,
            TotalRuns: s.TotalRuns,
            MembersEvaluated: s.MembersEvaluated,
            CacheHits: s.CacheHits,
            CacheHitRate: Math.Round(s.CacheHitRate, 4),
            TotalReviewItems: s.TotalReviewItems,
            AvgReviewItemsPerRun: Math.Round(s.AvgReviewItemsPerRun, 4),
            AffirmationsAccepted: s.AffirmationsAccepted,
            GeneratedDocsTracked: s.GeneratedDocsTracked,
            ManuallyEditedWithoutCodeChange: s.ManuallyEditedWithoutCodeChange,
            ManualEditRate: Math.Round(s.ManualEditRate, 4));

        var json = JsonSerializer.Serialize(dto, RescribeJsonContext.Default.JsonStatsReportDto);
        stdout.WriteLine(json);
    }

    private static JsonRunReportEnvelopeDto ToDto(RunReport report, string? workingDirectory)
    {
        var summary = new JsonRunSummaryDto(
            report.Summary.FilesChecked,
            report.Summary.MembersAnalyzed,
            report.Summary.CacheHits,
            report.Summary.AppliedSafe,
            report.Summary.AppliedUnsafe,
            report.Summary.ReviewRequired,
            report.Summary.FindingsTotal,
            report.Summary.ErrorsTotal);

        var findings = report.Findings.Select(f => new JsonFindingDto(
            DiagnosticId: f.DiagnosticId,
            FindingId: f.FindingId,
            Kind: f.Kind switch
            {
                FindingKind.ContractConflict => "contract_conflict",
                FindingKind.Policy => "policy",
                _ => "structural"
            },
            File: workingDirectory is not null
                ? ConfigParsingHelpers.FormatDisplayPath(f.File, workingDirectory)
                : f.File,
            Line: f.Line,
            Column: f.Column,
            Member: f.Member,
            Section: f.Section,
            Message: f.Message,
            Claim: f.Claim,
            ObservedBehavior: f.ObservedBehavior,
            Evidence: f.Evidence,
            Recommendation: f.Recommendation switch
            {
                ReviewRecommendation.LikelyIntentionalChange => "likely_intentional_change",
                ReviewRecommendation.LikelyDefect => "likely_defect",
                ReviewRecommendation.Uncertain => "uncertain",
                _ => null
            })
        {
            SidecarFile = f.SidecarFile is not null && workingDirectory is not null
                ? ConfigParsingHelpers.FormatDisplayPath(f.SidecarFile, workingDirectory) : f.SidecarFile,
            SidecarLine = f.SidecarLine
        }).ToArray();

        var applied = report.Applied.Select(a => new JsonAppliedEditDto(
            File: workingDirectory is not null
                ? ConfigParsingHelpers.FormatDisplayPath(a.File, workingDirectory)
                : a.File,
            Member: a.Member,
            Section: a.Section,
            Action: a.Action.ToString().ToLowerInvariant(),
            Category: a.Category.ToString().ToLowerInvariant())).ToArray();

        var errors = report.Errors.Select(e => new JsonOperationalErrorDto(
            DiagnosticId: e.DiagnosticId,
            File: e.File is not null && workingDirectory is not null
                ? ConfigParsingHelpers.FormatDisplayPath(e.File, workingDirectory)
                : e.File,
            Member: e.Member,
            Message: e.Message)).ToArray();

        return new JsonRunReportEnvelopeDto(
            SchemaVersion: report.SchemaVersion,
            Command: report.Command,
            Complete: report.Complete,
            Summary: summary,
            Findings: findings,
            Applied: applied,
            Errors: errors)
        {
            WrittenFiles = report.Command == "update"
                ? report.WrittenFiles.Select(path => ConfigParsingHelpers.FormatDisplayPath(path, workingDirectory)).ToArray()
                : null
        };
    }
}
