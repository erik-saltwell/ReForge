using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.AI;

namespace ReScribe.Core.Llm;

/// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='13bc2144c52f47cb']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Tag"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='13bc2144c52f47cb']/documentation/param[@name='Tag']/*" /></param>
/// <param name="Name"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='13bc2144c52f47cb']/documentation/param[@name='Name']/*" /></param>
/// <param name="Content"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='13bc2144c52f47cb']/documentation/param[@name='Content']/*" /></param>
public sealed record GeneratedDocSection(
    [property: JsonPropertyName("tag")] string Tag,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("content")] string Content);

/// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='27ff3de7e579495b']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Sections"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='27ff3de7e579495b']/documentation/param[@name='Sections']/*" /></param>
/// <param name="UseInheritDoc"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='27ff3de7e579495b']/documentation/param[@name='UseInheritDoc']/*" /></param>
public sealed record GenerateDocResponse(
    [property: JsonPropertyName("sections")] IReadOnlyList<GeneratedDocSection> Sections,
    [property: JsonPropertyName("use_inheritdoc")] bool UseInheritDoc);

/// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='096a1c27ad834aea']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="ElementId"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='096a1c27ad834aea']/documentation/param[@name='ElementId']/*" /></param>
/// <param name="ClaimText"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='096a1c27ad834aea']/documentation/param[@name='ClaimText']/*" /></param>
/// <param name="Judgment"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='096a1c27ad834aea']/documentation/param[@name='Judgment']/*" /></param>
/// <param name="ObservedBehavior"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='096a1c27ad834aea']/documentation/param[@name='ObservedBehavior']/*" /></param>
/// <param name="Evidence"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='096a1c27ad834aea']/documentation/param[@name='Evidence']/*" /></param>
/// <param name="Recommendation"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='096a1c27ad834aea']/documentation/param[@name='Recommendation']/*" /></param>
public sealed record AnalyzedClaim(
    [property: JsonPropertyName("element_id")] string ElementId,
    [property: JsonPropertyName("claim_text")] string ClaimText,
    [property: JsonPropertyName("judgment")] string Judgment,
    [property: JsonPropertyName("observed_behavior")] string? ObservedBehavior,
    [property: JsonPropertyName("evidence")] string Evidence,
    [property: JsonPropertyName("recommendation")] string? Recommendation);

/// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='f093fc5e57194329']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Action"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='f093fc5e57194329']/documentation/param[@name='Action']/*" /></param>
/// <param name="TargetElementId"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='f093fc5e57194329']/documentation/param[@name='TargetElementId']/*" /></param>
/// <param name="Tag"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='f093fc5e57194329']/documentation/param[@name='Tag']/*" /></param>
/// <param name="Name"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='f093fc5e57194329']/documentation/param[@name='Name']/*" /></param>
/// <param name="Content"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='f093fc5e57194329']/documentation/param[@name='Content']/*" /></param>
/// <param name="Classification"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='f093fc5e57194329']/documentation/param[@name='Classification']/*" /></param>
/// <param name="Reason"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='f093fc5e57194329']/documentation/param[@name='Reason']/*" /></param>
public sealed record ProposedDocEdit(
    [property: JsonPropertyName("action")] string Action,
    [property: JsonPropertyName("target_element_id")] string? TargetElementId,
    [property: JsonPropertyName("tag")] string Tag,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("content")] string? Content,
    [property: JsonPropertyName("classification")] string Classification,
    [property: JsonPropertyName("reason")] string Reason);

/// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='617485f2744143ff']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Claims"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='617485f2744143ff']/documentation/param[@name='Claims']/*" /></param>
/// <param name="ProposedEdits"><include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='617485f2744143ff']/documentation/param[@name='ProposedEdits']/*" /></param>
public sealed record AnalyzeDocResponse(
    [property: JsonPropertyName("claims")] IReadOnlyList<AnalyzedClaim> Claims,
    [property: JsonPropertyName("proposed_edits")] IReadOnlyList<ProposedDocEdit> ProposedEdits);

/// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='6e936f8a20904fb8']/documentation/*" />
public static class ResponseSchemas
{
    /// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='1adc7cdc93654aa6']/documentation/*" />
    public const string CurrentSchemaVersion = "schema-v2";

    /// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='cea30b941f8c4c93']/documentation/*" />
    public static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        WriteIndented = false
    };

    private const string GenerateDocSchemaJson = """
        {
          "type": "object",
          "additionalProperties": false,
          "required": ["sections", "use_inheritdoc"],
          "properties": {
            "sections": {
              "type": "array",
              "items": {
                "type": "object",
                "additionalProperties": false,
                "required": ["tag", "name", "content"],
                "properties": {
                  "tag": {
                    "type": "string",
                    "enum": ["summary", "typeparam", "param", "returns", "value"]
                  },
                  "name": {
                    "type": ["string", "null"]
                  },
                  "content": {
                    "type": "string"
                  }
                }
              }
            },
            "use_inheritdoc": {
              "type": "boolean"
            }
          }
        }
        """;

    private const string AnalyzeDocSchemaJson = """
        {
          "type": "object",
          "additionalProperties": false,
          "required": ["claims", "proposed_edits"],
          "properties": {
            "claims": {
              "type": "array",
              "items": {
                "type": "object",
                "additionalProperties": false,
                "required": ["element_id", "claim_text", "evidence", "judgment", "observed_behavior", "recommendation"],
                "properties": {
                  "element_id": { "type": "string" },
                  "claim_text": { "type": "string" },
                  "evidence": { "type": "string" },
                  "judgment": {
                    "type": "string",
                    "enum": ["Supported", "Contradicted", "Unverifiable"]
                  },
                  "observed_behavior": { "type": ["string", "null"] },
                  "recommendation": {
                    "anyOf": [
                      {
                        "type": "string",
                        "enum": ["likely_intentional_change", "likely_defect", "uncertain"]
                      },
                      {
                        "type": "null"
                      }
                    ]
                  }
                }
              }
            },
            "proposed_edits": {
              "type": "array",
              "items": {
                "type": "object",
                "additionalProperties": false,
                "required": ["action", "target_element_id", "tag", "name", "content", "classification", "reason"],
                "properties": {
                  "action": {
                    "type": "string",
                    "enum": ["add_section", "update_section", "remove_section"]
                  },
                  "target_element_id": { "type": ["string", "null"] },
                  "tag": {
                    "type": "string",
                    "enum": ["summary", "typeparam", "param", "returns", "value"]
                  },
                  "name": { "type": ["string", "null"] },
                  "content": { "type": ["string", "null"] },
                  "classification": {
                    "type": "string",
                    "enum": ["safe_additive", "safe_structural", "contract_change"]
                  },
                  "reason": { "type": "string" }
                }
              }
            }
          }
        }
        """;

    /// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='557d3309597840ba']/documentation/*" />
    public static JsonElement GenerateDocSchemaElement { get; } = ParseElement(GenerateDocSchemaJson);

    /// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='2c578e5ec75d41b0']/documentation/*" />
    public static JsonElement AnalyzeDocSchemaElement { get; } = ParseElement(AnalyzeDocSchemaJson);

    /// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='efe46a6ca86d4522']/documentation/*" />
    public static ChatResponseFormatJson GenerateDocResponseFormat { get; } =
        ChatResponseFormat.ForJsonSchema(
            GenerateDocSchemaElement,
            schemaName: "rescribe_generate_doc",
            schemaDescription: "Generated C# XML documentation sections for an undocumented member.");

    /// <include file="ResponseSchemas.rescribe.xml" path="doc/members/member[@id='e1d8d60c9953405a']/documentation/*" />
    public static ChatResponseFormatJson AnalyzeDocResponseFormat { get; } =
        ChatResponseFormat.ForJsonSchema(
            AnalyzeDocSchemaElement,
            schemaName: "rescribe_analyze_doc",
            schemaDescription: "Claim judgments and typed XML documentation maintenance edits.");

    private static JsonElement ParseElement(string json)
    {
        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.Clone();
    }
}
