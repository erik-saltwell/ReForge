using System.Collections.Frozen;

namespace ReScribe.Core.Models;

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='437deab183044664']/documentation/*" />
public enum ConfigLayer
{
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='204d05d02f8445af']/documentation/*" />
    Default,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='4a651dc389b84baa']/documentation/*" />
    Toml,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='b9e5734db83449bc']/documentation/*" />
    EditorConfig,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='638a657002c94525']/documentation/*" />
    Cli
}

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='71e4d3e54e2d491e']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Layer"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='71e4d3e54e2d491e']/documentation/param[@name='Layer']/*" /></param>
/// <param name="FilePath"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='71e4d3e54e2d491e']/documentation/param[@name='FilePath']/*" /></param>
/// <param name="LineNumber"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='71e4d3e54e2d491e']/documentation/param[@name='LineNumber']/*" /></param>
public sealed record ConfigOrigin(ConfigLayer Layer, string? FilePath = null, int? LineNumber = null)
{
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='571fb8ded40f4d84']/documentation/*" />
    public static ConfigOrigin Default { get; } = new(ConfigLayer.Default);

    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='6353cd7827424f0f']/documentation/*" />
    public static ConfigOrigin Cli { get; } = new(ConfigLayer.Cli);

    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='202e929dc48d4ff0']/documentation/*" />
    public string Format() => Layer switch
    {
        ConfigLayer.Default => "[default]",
        ConfigLayer.Cli => "[cli]",
        ConfigLayer.Toml or ConfigLayer.EditorConfig when FilePath is not null && LineNumber is not null
            => $"[{FilePath}:{LineNumber}]",
        ConfigLayer.Toml or ConfigLayer.EditorConfig when FilePath is not null
            => $"[{FilePath}]",
        _ => $"[{Layer.ToString().ToLowerInvariant()}]"
    };
}

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='4ad55a5a142f4a77']/documentation/*[not(self::param or self::typeparam)]" />
/// <typeparam name="T"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='4ad55a5a142f4a77']/documentation/typeparam[@name='T']/*" /></typeparam>
/// <param name="Value"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='4ad55a5a142f4a77']/documentation/param[@name='Value']/*" /></param>
/// <param name="Origin"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='4ad55a5a142f4a77']/documentation/param[@name='Origin']/*" /></param>
public sealed record ResolvedValue<T>(T Value, ConfigOrigin Origin);

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='50f9bfa9efad4210']/documentation/*" />
public enum VisibilityLevel
{
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='553d7c0d658c4317']/documentation/*" />
    Public,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='af0b4bdfb52e4c5f']/documentation/*" />
    Internal,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='3b7d773a559241d3']/documentation/*" />
    Private
}

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='2488c8e7afd14453']/documentation/*" />
public enum DocSection
{
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='730971912c1c4e50']/documentation/*" />
    Summary,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='4a5970595329456c']/documentation/*" />
    Param,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='7c11485b61ed4144']/documentation/*" />
    Returns,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='f5e500c19ec14486']/documentation/*" />
    TypeParam,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='c952568d4f074385']/documentation/*" />
    Value,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='74fce8e5e4d34ba4']/documentation/*" />
    Exception,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='90d7b08ba7c248b6']/documentation/*" />
    Remarks,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='c697bf6f1e29427a']/documentation/*" />
    Example,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='fa461aeadbf941c6']/documentation/*" />
    SeeAlso
}

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='902169e274654f82']/documentation/*" />
public enum SectionPolicy
{
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='5a1354f917b045cc']/documentation/*" />
    Required,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='23a77bf705f045b1']/documentation/*" />
    Optional,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='db6aedbf0f684e86']/documentation/*" />
    Remove,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='dfc03b0b83844599']/documentation/*" />
    Ignore
}

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='43a7f05ae2d449ba']/documentation/*" />
public enum OutputFormat
{
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='e3021a9f2ed64e05']/documentation/*" />
    Concise,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='f5877cb589484536']/documentation/*" />
    Full,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='7b3f7b4a7ac44166']/documentation/*" />
    Json
}

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='92c123e8f63a4899']/documentation/*" />
public enum ColorMode
{
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='b1729af5b1fa490c']/documentation/*" />
    Auto,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='5a2741f1e7ae474a']/documentation/*" />
    Always,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='2292804dc8c9417a']/documentation/*" />
    Never
}

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='1df6087d71b14baf']/documentation/*" />
public enum LlmProviderKind
{
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='7ae7320d223d4da1']/documentation/*" />
    OpenAi,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='1d02624dfd594743']/documentation/*" />
    Anthropic,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='ae6f5645180d4ef4']/documentation/*" />
    Gemini,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='7a0be27af63a4543']/documentation/*" />
    AzureOpenAi,
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='095ab43539424b4e']/documentation/*" />
    OpenAiCompatible
}

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='440f399d25fa4818']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Provider"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='440f399d25fa4818']/documentation/param[@name='Provider']/*" /></param>
/// <param name="Model"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='440f399d25fa4818']/documentation/param[@name='Model']/*" /></param>
/// <param name="Endpoint"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='440f399d25fa4818']/documentation/param[@name='Endpoint']/*" /></param>
/// <param name="ApiKeyEnv"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='440f399d25fa4818']/documentation/param[@name='ApiKeyEnv']/*" /></param>
/// <param name="Concurrency"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='440f399d25fa4818']/documentation/param[@name='Concurrency']/*" /></param>
/// <param name="MaxRetries"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='440f399d25fa4818']/documentation/param[@name='MaxRetries']/*" /></param>
/// <param name="TimeoutSeconds"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='440f399d25fa4818']/documentation/param[@name='TimeoutSeconds']/*" /></param>
public sealed record LlmConfig(
    LlmProviderKind? Provider = null,
    string? Model = null,
    Uri? Endpoint = null,
    string? ApiKeyEnv = null,
    int Concurrency = 6,
    int MaxRetries = 3,
    int TimeoutSeconds = 60);

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='cc3115c7aeef4f98']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="FilePath"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='cc3115c7aeef4f98']/documentation/param[@name='FilePath']/*" /></param>
/// <param name="MinVisibility"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='cc3115c7aeef4f98']/documentation/param[@name='MinVisibility']/*" /></param>
/// <param name="Sections"><include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='cc3115c7aeef4f98']/documentation/param[@name='Sections']/*" /></param>
public sealed record ResolvedFileConfig(
    string FilePath,
    ResolvedValue<VisibilityLevel> MinVisibility,
    IReadOnlyDictionary<DocSection, ResolvedValue<SectionPolicy>> Sections);

/// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='9341e1b5b0964ab3']/documentation/*" />
public static class DocSectionMatrix
{
    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='8f8567b351d14cf5']/documentation/*" />
    public static IReadOnlyList<DocSection> AllSections { get; } =
    [
        DocSection.Summary,
        DocSection.Param,
        DocSection.Returns,
        DocSection.TypeParam,
        DocSection.Value,
        DocSection.Exception,
        DocSection.Remarks,
        DocSection.Example,
        DocSection.SeeAlso
    ];

    private static readonly FrozenDictionary<string, DocSection> SelectorMap =
        new Dictionary<string, DocSection>(StringComparer.OrdinalIgnoreCase)
        {
            ["summary"] = DocSection.Summary,
            ["param"] = DocSection.Param,
            ["returns"] = DocSection.Returns,
            ["typeparam"] = DocSection.TypeParam,
            ["value"] = DocSection.Value,
            ["exception"] = DocSection.Exception,
            ["remarks"] = DocSection.Remarks,
            ["example"] = DocSection.Example,
            ["seealso"] = DocSection.SeeAlso
        }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='8b61671769e74300']/documentation/*" />
    public static SectionPolicy GetDefaultPolicy(DocSection section) => section switch
    {
        DocSection.Summary => SectionPolicy.Required,
        DocSection.Param => SectionPolicy.Required,
        DocSection.Returns => SectionPolicy.Required,
        DocSection.TypeParam => SectionPolicy.Required,
        DocSection.Value => SectionPolicy.Optional,
        DocSection.Exception => SectionPolicy.Ignore,
        DocSection.Remarks => SectionPolicy.Ignore,
        DocSection.Example => SectionPolicy.Ignore,
        DocSection.SeeAlso => SectionPolicy.Ignore,
        _ => throw new ArgumentOutOfRangeException(nameof(section), section, "Unknown documentation section.")
    };

    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='a6f104a8706c450b']/documentation/*" />
    public static bool IsSemanticSupported(DocSection section) => section is
        DocSection.Summary or
        DocSection.Param or
        DocSection.Returns or
        DocSection.TypeParam or
        DocSection.Value;

    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='229d7d6e65714458']/documentation/*" />
    public static bool IsSupported(DocSection section, SectionPolicy policy) =>
        policy is SectionPolicy.Remove or SectionPolicy.Ignore || IsSemanticSupported(section);

    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='c62cf8f925a748ed']/documentation/*" />
    public static bool TryParseSelector(string? selector, out DocSection section)
    {
        if (string.IsNullOrWhiteSpace(selector))
        {
            section = default;
            return false;
        }

        return SelectorMap.TryGetValue(selector, out section);
    }

    /// <include file="ConfigModels.rescribe.xml" path="doc/members/member[@id='770a508b476847b0']/documentation/*" />
    public static string ToSelectorName(DocSection section) => section switch
    {
        DocSection.Summary => "summary",
        DocSection.Param => "param",
        DocSection.Returns => "returns",
        DocSection.TypeParam => "typeparam",
        DocSection.Value => "value",
        DocSection.Exception => "exception",
        DocSection.Remarks => "remarks",
        DocSection.Example => "example",
        DocSection.SeeAlso => "seealso",
        _ => throw new ArgumentOutOfRangeException(nameof(section), section, "Unknown documentation section.")
    };
}
