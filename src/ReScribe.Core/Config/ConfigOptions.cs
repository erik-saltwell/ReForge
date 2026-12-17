using ReScribe.Core.Models;

namespace ReScribe.Core.Config;

/// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='6e2a255d98f642b9']/documentation/*" />
public interface IEnvironmentReader
{
    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='003a9e2182944d7b']/documentation/*" />
    string? GetEnvironmentVariable(string name);
}

/// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='b6c6333babca47cc']/documentation/*" />
public sealed class SystemEnvironmentReader : IEnvironmentReader
{
    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='10b99ea9b1924ae1']/documentation/*" />
    public static SystemEnvironmentReader Instance { get; } = new();

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='422c8086a820460a']/documentation/*" />
    public string? GetEnvironmentVariable(string name) => Environment.GetEnvironmentVariable(name);
}

/// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="ConfigPath"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='ConfigPath']/*" /></param>
/// <param name="Isolated"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='Isolated']/*" /></param>
/// <param name="MinVisibility"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='MinVisibility']/*" /></param>
/// <param name="RequireSelectors"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='RequireSelectors']/*" /></param>
/// <param name="OptionalSelectors"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='OptionalSelectors']/*" /></param>
/// <param name="RemoveSelectors"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='RemoveSelectors']/*" /></param>
/// <param name="IgnoreSelectors"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='IgnoreSelectors']/*" /></param>
/// <param name="ExcludePatterns"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='ExcludePatterns']/*" /></param>
/// <param name="ForceExclude"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='ForceExclude']/*" /></param>
/// <param name="Provider"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='Provider']/*" /></param>
/// <param name="Model"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='Model']/*" /></param>
/// <param name="OutputFormat"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='OutputFormat']/*" /></param>
/// <param name="CacheDir"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='346ca125275a49ff']/documentation/param[@name='CacheDir']/*" /></param>
public sealed record CliConfigOverrides(
    string? ConfigPath = null,
    bool Isolated = false,
    VisibilityLevel? MinVisibility = null,
    IReadOnlyList<string>? RequireSelectors = null,
    IReadOnlyList<string>? OptionalSelectors = null,
    IReadOnlyList<string>? RemoveSelectors = null,
    IReadOnlyList<string>? IgnoreSelectors = null,
    IReadOnlyList<string>? ExcludePatterns = null,
    bool ForceExclude = false,
    LlmProviderKind? Provider = null,
    string? Model = null,
    OutputFormat? OutputFormat = null,
    string? CacheDir = null)
{
    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='dc7a3829ea7f449d']/documentation/*" />
    public static CliConfigOverrides Empty { get; } = new();
}

/// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='2f343d9c8efc40ab']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Provider"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='2f343d9c8efc40ab']/documentation/param[@name='Provider']/*" /></param>
/// <param name="Model"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='2f343d9c8efc40ab']/documentation/param[@name='Model']/*" /></param>
/// <param name="Endpoint"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='2f343d9c8efc40ab']/documentation/param[@name='Endpoint']/*" /></param>
/// <param name="ApiKeyEnv"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='2f343d9c8efc40ab']/documentation/param[@name='ApiKeyEnv']/*" /></param>
/// <param name="Concurrency"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='2f343d9c8efc40ab']/documentation/param[@name='Concurrency']/*" /></param>
/// <param name="MaxRetries"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='2f343d9c8efc40ab']/documentation/param[@name='MaxRetries']/*" /></param>
/// <param name="TimeoutSeconds"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='2f343d9c8efc40ab']/documentation/param[@name='TimeoutSeconds']/*" /></param>
public sealed record TomlLlmSection(
    ResolvedValue<LlmProviderKind>? Provider = null,
    ResolvedValue<string>? Model = null,
    ResolvedValue<Uri>? Endpoint = null,
    ResolvedValue<string>? ApiKeyEnv = null,
    ResolvedValue<int>? Concurrency = null,
    ResolvedValue<int>? MaxRetries = null,
    ResolvedValue<int>? TimeoutSeconds = null)
{
    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='6cfb1c213c054c1c']/documentation/*" />
    public static TomlLlmSection Empty { get; } = new();
}

/// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="FilePath"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/param[@name='FilePath']/*" /></param>
/// <param name="DisplayPath"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/param[@name='DisplayPath']/*" /></param>
/// <param name="MinVisibility"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/param[@name='MinVisibility']/*" /></param>
/// <param name="Exclude"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/param[@name='Exclude']/*" /></param>
/// <param name="OutputFormat"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/param[@name='OutputFormat']/*" /></param>
/// <param name="CacheDir"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/param[@name='CacheDir']/*" /></param>
/// <param name="Llm"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/param[@name='Llm']/*" /></param>
/// <param name="SectionAll"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/param[@name='SectionAll']/*" /></param>
/// <param name="Sections"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='4b7069b3630f4b57']/documentation/param[@name='Sections']/*" /></param>
public sealed record TomlConfigDocument(
    string FilePath,
    string DisplayPath,
    ResolvedValue<VisibilityLevel>? MinVisibility,
    IReadOnlyList<ResolvedValue<string>> Exclude,
    ResolvedValue<OutputFormat>? OutputFormat,
    ResolvedValue<string>? CacheDir,
    TomlLlmSection Llm,
    ResolvedValue<SectionPolicy>? SectionAll,
    IReadOnlyDictionary<DocSection, ResolvedValue<SectionPolicy>> Sections)
{
    public ResolvedValue<string>? SidecarDir { get; init; }
}

/// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Provider"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='Provider']/*" /></param>
/// <param name="Model"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='Model']/*" /></param>
/// <param name="Endpoint"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='Endpoint']/*" /></param>
/// <param name="ApiKeyEnv"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='ApiKeyEnv']/*" /></param>
/// <param name="ApiKeyPresent"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='ApiKeyPresent']/*" /></param>
/// <param name="Concurrency"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='Concurrency']/*" /></param>
/// <param name="MaxRetries"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='MaxRetries']/*" /></param>
/// <param name="TimeoutSeconds"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='TimeoutSeconds']/*" /></param>
/// <param name="ApiKeySource"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='ApiKeySource']/*" /></param>
/// <param name="CredentialsFilePath"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='1c04368aeb3043d5']/documentation/param[@name='CredentialsFilePath']/*" /></param>
public sealed record ResolvedLlmConfig(
    ResolvedValue<LlmProviderKind?> Provider,
    ResolvedValue<string?> Model,
    ResolvedValue<Uri?> Endpoint,
    ResolvedValue<string?> ApiKeyEnv,
    bool ApiKeyPresent,
    ResolvedValue<int> Concurrency,
    ResolvedValue<int> MaxRetries,
    ResolvedValue<int> TimeoutSeconds,
    ApiKeySource ApiKeySource = ApiKeySource.None,
    string? CredentialsFilePath = null)
{
    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='e4ccb4366e7040b2']/documentation/*" />
    public LlmConfig ToLlmConfig() => new(
        Provider.Value,
        Model.Value,
        Endpoint.Value,
        ApiKeyEnv.Value,
        Concurrency.Value,
        MaxRetries.Value,
        TimeoutSeconds.Value);
}

/// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='02e3f9aa3f3740a3']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="WorkspaceRoot"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='02e3f9aa3f3740a3']/documentation/param[@name='WorkspaceRoot']/*" /></param>
/// <param name="TomlConfigPath"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='02e3f9aa3f3740a3']/documentation/param[@name='TomlConfigPath']/*" /></param>
/// <param name="Isolated"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='02e3f9aa3f3740a3']/documentation/param[@name='Isolated']/*" /></param>
/// <param name="OutputFormat"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='02e3f9aa3f3740a3']/documentation/param[@name='OutputFormat']/*" /></param>
/// <param name="CacheDir"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='02e3f9aa3f3740a3']/documentation/param[@name='CacheDir']/*" /></param>
/// <param name="Llm"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='02e3f9aa3f3740a3']/documentation/param[@name='Llm']/*" /></param>
/// <param name="ExcludePatterns"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='02e3f9aa3f3740a3']/documentation/param[@name='ExcludePatterns']/*" /></param>
/// <param name="ForceExclude"><include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='02e3f9aa3f3740a3']/documentation/param[@name='ForceExclude']/*" /></param>
public sealed record ResolvedProjectConfig(
    string WorkspaceRoot,
    string? TomlConfigPath,
    bool Isolated,
    ResolvedValue<OutputFormat> OutputFormat,
    ResolvedValue<string> CacheDir,
    ResolvedLlmConfig Llm,
    IReadOnlyList<ResolvedValue<string>> ExcludePatterns,
    bool ForceExclude)
{
    public ResolvedValue<string>? SidecarDir { get; init; }
}

/// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='28e60f50b382434e']/documentation/*" />
public static class ConfigParsingHelpers
{
    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='a4848cf873af4bb0']/documentation/*" />
    public static bool TryParseVisibility(string value, out VisibilityLevel level)
    {
        if (value.Equals("public", StringComparison.OrdinalIgnoreCase))
        {
            level = VisibilityLevel.Public;
            return true;
        }

        if (value.Equals("internal", StringComparison.OrdinalIgnoreCase))
        {
            level = VisibilityLevel.Internal;
            return true;
        }

        if (value.Equals("private", StringComparison.OrdinalIgnoreCase))
        {
            level = VisibilityLevel.Private;
            return true;
        }

        level = default;
        return false;
    }

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='fd25aedb88c84d44']/documentation/*" />
    public static string FormatVisibility(VisibilityLevel level) => level switch
    {
        VisibilityLevel.Public => "public",
        VisibilityLevel.Internal => "internal",
        VisibilityLevel.Private => "private",
        _ => throw new ArgumentOutOfRangeException(nameof(level), level, null)
    };

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='c7572219b61c4895']/documentation/*" />
    public static bool TryParseSectionPolicy(string value, out SectionPolicy policy)
    {
        if (value.Equals("required", StringComparison.OrdinalIgnoreCase))
        {
            policy = SectionPolicy.Required;
            return true;
        }

        if (value.Equals("optional", StringComparison.OrdinalIgnoreCase))
        {
            policy = SectionPolicy.Optional;
            return true;
        }

        if (value.Equals("remove", StringComparison.OrdinalIgnoreCase))
        {
            policy = SectionPolicy.Remove;
            return true;
        }

        if (value.Equals("ignore", StringComparison.OrdinalIgnoreCase))
        {
            policy = SectionPolicy.Ignore;
            return true;
        }

        policy = default;
        return false;
    }

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='3ea79f8087d3444e']/documentation/*" />
    public static string FormatSectionPolicy(SectionPolicy policy) => policy switch
    {
        SectionPolicy.Required => "required",
        SectionPolicy.Optional => "optional",
        SectionPolicy.Remove => "remove",
        SectionPolicy.Ignore => "ignore",
        _ => throw new ArgumentOutOfRangeException(nameof(policy), policy, null)
    };

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='ebdf6b0547cd4012']/documentation/*" />
    public static bool TryParseOutputFormat(string value, out OutputFormat format)
    {
        if (value.Equals("concise", StringComparison.OrdinalIgnoreCase))
        {
            format = OutputFormat.Concise;
            return true;
        }

        if (value.Equals("full", StringComparison.OrdinalIgnoreCase))
        {
            format = OutputFormat.Full;
            return true;
        }

        if (value.Equals("json", StringComparison.OrdinalIgnoreCase))
        {
            format = OutputFormat.Json;
            return true;
        }

        format = default;
        return false;
    }

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='9453a4290898469d']/documentation/*" />
    public static string FormatOutputFormat(OutputFormat format) => format switch
    {
        OutputFormat.Concise => "concise",
        OutputFormat.Full => "full",
        OutputFormat.Json => "json",
        _ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
    };

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='ccf53b5ebaca49a3']/documentation/*" />
    public static bool TryParseColorMode(string value, out ColorMode mode)
    {
        if (value.Equals("auto", StringComparison.OrdinalIgnoreCase))
        {
            mode = ColorMode.Auto;
            return true;
        }

        if (value.Equals("always", StringComparison.OrdinalIgnoreCase))
        {
            mode = ColorMode.Always;
            return true;
        }

        if (value.Equals("never", StringComparison.OrdinalIgnoreCase))
        {
            mode = ColorMode.Never;
            return true;
        }

        mode = default;
        return false;
    }

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='01102d8d70424b64']/documentation/*" />
    public static bool TryParseProvider(string value, out LlmProviderKind provider)
    {
        if (value.Equals("openai", StringComparison.OrdinalIgnoreCase))
        {
            provider = LlmProviderKind.OpenAi;
            return true;
        }

        if (value.Equals("anthropic", StringComparison.OrdinalIgnoreCase))
        {
            provider = LlmProviderKind.Anthropic;
            return true;
        }

        if (value.Equals("gemini", StringComparison.OrdinalIgnoreCase))
        {
            provider = LlmProviderKind.Gemini;
            return true;
        }

        if (value.Equals("azure-openai", StringComparison.OrdinalIgnoreCase))
        {
            provider = LlmProviderKind.AzureOpenAi;
            return true;
        }

        if (value.Equals("openai-compatible", StringComparison.OrdinalIgnoreCase))
        {
            provider = LlmProviderKind.OpenAiCompatible;
            return true;
        }

        provider = default;
        return false;
    }

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='80fe621213a5430f']/documentation/*" />
    public static string FormatProvider(LlmProviderKind provider) => provider switch
    {
        LlmProviderKind.OpenAi => "openai",
        LlmProviderKind.Anthropic => "anthropic",
        LlmProviderKind.Gemini => "gemini",
        LlmProviderKind.AzureOpenAi => "azure-openai",
        LlmProviderKind.OpenAiCompatible => "openai-compatible",
        _ => throw new ArgumentOutOfRangeException(nameof(provider), provider, null)
    };

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='c59be7fbea904d7a']/documentation/*" />
    public static string? GetDefaultApiKeyEnv(LlmProviderKind? provider) => provider switch
    {
        LlmProviderKind.OpenAi => "OPENAI_API_KEY",
        LlmProviderKind.Anthropic => "ANTHROPIC_API_KEY",
        LlmProviderKind.Gemini => "GEMINI_API_KEY",
        LlmProviderKind.AzureOpenAi => "AZURE_OPENAI_API_KEY",
        LlmProviderKind.OpenAiCompatible => null,
        null => null,
        _ => throw new ArgumentOutOfRangeException(nameof(provider), provider, null)
    };

    /// <include file="ConfigOptions.rescribe.xml" path="doc/members/member[@id='db089964e2e24536']/documentation/*" />
    public static string FormatDisplayPath(string fullPath, string? workspaceRoot)
    {
        var normalizedFull = Path.GetFullPath(fullPath);
        if (!string.IsNullOrEmpty(workspaceRoot))
        {
            var normalizedRoot = Path.GetFullPath(workspaceRoot);
            var relative = Path.GetRelativePath(normalizedRoot, normalizedFull);
            if (!relative.StartsWith("..", StringComparison.Ordinal) && !Path.IsPathRooted(relative))
            {
                return relative.Replace('\\', '/');
            }
        }

        return normalizedFull.Replace('\\', '/');
    }
}
