using System.Text;
using ReScribe.Core.Models;
using Tomlyn;
using Tomlyn.Model;

namespace ReScribe.Core.Config;

/// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='ce328dd669ec41cb']/documentation/*" />
public enum ApiKeySource
{
    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='8cb1dd445f484518']/documentation/*" />
    None,
    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='5ed98929369d489b']/documentation/*" />
    Environment,
    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='faa029c5d2744cf9']/documentation/*" />
    CredentialsFile
}

/// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='348a4b6d0ca242f8']/documentation/*" />
public interface ICredentialsStore
{
    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='1b00eeb229c44f48']/documentation/*" />
    string FilePath { get; }

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='89f3d17a0a224906']/documentation/*" />
    string? TryGetApiKey(LlmProviderKind provider);

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='a5b6280bb535485e']/documentation/*" />
    bool HasApiKey(LlmProviderKind provider);

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='ddaf2adadc27432f']/documentation/*" />
    IReadOnlyList<LlmProviderKind> ListConfiguredProviders();

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='110f02045dd24843']/documentation/*" />
    void SetApiKey(LlmProviderKind provider, string apiKey);

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='9062df6a640f4f3f']/documentation/*" />
    bool ClearApiKey(LlmProviderKind provider);

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='83960e7b7e174842']/documentation/*" />
    int ClearAll();
}

/// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='dc260ed2b5e64e61']/documentation/*" />
public sealed class EmptyCredentialsStore : ICredentialsStore
{
    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='206316dbe63045b9']/documentation/*" />
    public static EmptyCredentialsStore Instance { get; } = new();

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='8b820f1842564a45']/documentation/*" />
    public string FilePath => string.Empty;

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='8fb9476ecffd4ca7']/documentation/*" />
    public string? TryGetApiKey(LlmProviderKind provider) => null;

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='0f58cd9a2ae04093']/documentation/*" />
    public bool HasApiKey(LlmProviderKind provider) => false;

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='a055b626f4174de9']/documentation/*" />
    public IReadOnlyList<LlmProviderKind> ListConfiguredProviders() => [];

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='541888b979384624']/documentation/*" />
    public void SetApiKey(LlmProviderKind provider, string apiKey) =>
        throw new NotSupportedException("EmptyCredentialsStore is read-only.");

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='eafcda076fdc492e']/documentation/*" />
    public bool ClearApiKey(LlmProviderKind provider) => false;

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='088899a152a44bd0']/documentation/*" />
    public int ClearAll() => 0;
}

/// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='ea5c6d6994eb4078']/documentation/*" />
public sealed class FileCredentialsStore : ICredentialsStore
{
    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='08a2a5165a124be6']/documentation/*" />
    public const int CurrentSchemaVersion = 1;
    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='d20a53901cbd441d']/documentation/*" />
    public const string FileName = "credentials.toml";

    private readonly string _filePath;

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='6cb8c59cdedb4d5a']/documentation/*" />
    public FileCredentialsStore(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        _filePath = Path.GetFullPath(filePath);
    }

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='68daace4e0a245cf']/documentation/*" />
    public string FilePath => _filePath;

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='0b402e2bcd9d4941']/documentation/*" />
    public static FileCredentialsStore CreateDefault(
        string? userHomeOverride = null,
        IEnvironmentReader? env = null) =>
        new(ResolveDefaultFilePath(userHomeOverride, env));

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='3cf08a962f77496a']/documentation/*" />
    public static string ResolveDefaultFilePath(
        string? userHomeOverride = null,
        IEnvironmentReader? env = null)
    {
        if (OperatingSystem.IsWindows())
        {
            var appData = !string.IsNullOrWhiteSpace(userHomeOverride)
                ? Path.Combine(Path.GetFullPath(userHomeOverride), "AppData", "Roaming")
                : Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            if (string.IsNullOrWhiteSpace(appData))
            {
                throw new ConfigurationException(
                    "Unable to resolve %APPDATA% for ReScribe credentials storage.");
            }

            return Path.Combine(appData, "rescribe", FileName);
        }

        if (string.IsNullOrWhiteSpace(userHomeOverride))
        {
            var xdg = (env ?? SystemEnvironmentReader.Instance).GetEnvironmentVariable("XDG_CONFIG_HOME");
            if (!string.IsNullOrWhiteSpace(xdg))
            {
                return Path.Combine(Path.GetFullPath(xdg), "rescribe", FileName);
            }
        }

        var home = !string.IsNullOrWhiteSpace(userHomeOverride)
            ? Path.GetFullPath(userHomeOverride)
            : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        if (string.IsNullOrWhiteSpace(home))
        {
            throw new ConfigurationException(
                "Unable to resolve user home directory for ReScribe credentials storage.");
        }

        return Path.Combine(home, ".config", "rescribe", FileName);
    }

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='a2e17f8bd3704ef4']/documentation/*" />
    public string? TryGetApiKey(LlmProviderKind provider)
    {
        var entries = LoadMap();
        return entries.TryGetValue(provider, out var key) && !string.IsNullOrWhiteSpace(key)
            ? key
            : null;
    }

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='b3fe50aef3174c5b']/documentation/*" />
    public bool HasApiKey(LlmProviderKind provider) => TryGetApiKey(provider) is not null;

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='fca186dbea3b4451']/documentation/*" />
    public IReadOnlyList<LlmProviderKind> ListConfiguredProviders()
    {
        var entries = LoadMap();
        return entries.Keys
            .OrderBy(p => ConfigParsingHelpers.FormatProvider(p), StringComparer.Ordinal)
            .ToArray();
    }

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='b3b0fc68ef7a4556']/documentation/*" />
    public void SetApiKey(LlmProviderKind provider, string apiKey)
    {
        var trimmed = apiKey?.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            throw new ConfigurationException("API key cannot be empty.");
        }

        var entries = LoadMap();
        entries[provider] = trimmed;
        SaveMapAtomic(entries);
    }

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='600969a333bc4a7f']/documentation/*" />
    public bool ClearApiKey(LlmProviderKind provider)
    {
        if (!File.Exists(_filePath))
        {
            return false;
        }

        var entries = LoadMap();
        if (!entries.Remove(provider))
        {
            return false;
        }

        if (entries.Count == 0)
        {
            File.Delete(_filePath);
        }
        else
        {
            SaveMapAtomic(entries);
        }

        return true;
    }

    /// <include file="CredentialsStore.rescribe.xml" path="doc/members/member[@id='79d85d4586a9401e']/documentation/*" />
    public int ClearAll()
    {
        if (!File.Exists(_filePath))
        {
            return 0;
        }

        var count = LoadMap().Count;
        File.Delete(_filePath);
        return count;
    }

    private Dictionary<LlmProviderKind, string> LoadMap()
    {
        var map = new Dictionary<LlmProviderKind, string>();
        if (!File.Exists(_filePath))
        {
            return map;
        }

        var content = File.ReadAllText(_filePath, Encoding.UTF8);
        if (string.IsNullOrWhiteSpace(content))
        {
            return map;
        }

        TomlTable table;
        try
        {
            table = TomlSerializer.Deserialize<TomlTable>(content)
                ?? throw new ConfigurationException($"Credentials file '{_filePath}' is empty.", _filePath);
        }
        catch (ConfigurationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ConfigurationException($"Malformed TOML in credentials file '{_filePath}': {ex.Message}", _filePath);
        }

        if (!table.TryGetValue("schema_version", out var svObj) || svObj is not long sv || sv != CurrentSchemaVersion)
        {
            throw new ConfigurationException(
                $"Unsupported or missing 'schema_version' in credentials file '{_filePath}'. Expected {CurrentSchemaVersion}.",
                _filePath);
        }

        if (table.TryGetValue("providers", out var provObj))
        {
            if (provObj is not TomlTable provTable)
            {
                throw new ConfigurationException(
                    $"'[providers]' in credentials file '{_filePath}' must be a TOML table.",
                    _filePath);
            }

            foreach (var (rawKey, rawVal) in provTable)
            {
                if (!ConfigParsingHelpers.TryParseProvider(rawKey, out var provider))
                {
                    throw new ConfigurationException(
                        $"Unknown provider '{rawKey}' in credentials file '{_filePath}'.",
                        _filePath);
                }

                if (rawVal is not string secret || string.IsNullOrWhiteSpace(secret))
                {
                    throw new ConfigurationException(
                        $"Provider '{rawKey}' in credentials file '{_filePath}' must have a non-empty string key.",
                        _filePath);
                }

                map[provider] = secret.Trim();
            }
        }

        return map;
    }

    private void SaveMapAtomic(Dictionary<LlmProviderKind, string> entries)
    {
        var dir = Path.GetDirectoryName(_filePath)
            ?? throw new ConfigurationException($"Invalid credentials file path '{_filePath}'.");

        Directory.CreateDirectory(dir);
        if (!OperatingSystem.IsWindows())
        {
            File.SetUnixFileMode(dir, UnixFileMode.UserRead | UnixFileMode.UserWrite | UnixFileMode.UserExecute);
        }

        var sb = new StringBuilder();
        sb.Append("schema_version = ").Append(CurrentSchemaVersion).Append('\n');
        sb.Append('\n');
        sb.Append("[providers]\n");

        foreach (var kv in entries.OrderBy(k => ConfigParsingHelpers.FormatProvider(k.Key), StringComparer.Ordinal))
        {
            var provName = ConfigParsingHelpers.FormatProvider(kv.Key);
            sb.Append(provName).Append(" = ").Append(EscapeTomlString(kv.Value)).Append('\n');
        }

        var tempPath = Path.Combine(dir, $".{FileName}.{Guid.NewGuid():N}.tmp");
        try
        {
            if (!OperatingSystem.IsWindows())
            {
                // Create temp file with owner-only 0600 permissions before writing secret bytes!
                var opts = new FileStreamOptions
                {
                    Mode = FileMode.CreateNew,
                    Access = FileAccess.Write,
                    Share = FileShare.None,
                    UnixCreateMode = UnixFileMode.UserRead | UnixFileMode.UserWrite
                };
                using var fs = new FileStream(tempPath, opts);
                using var writer = new StreamWriter(fs, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
                writer.Write(sb.ToString());
                writer.Flush();
            }
            else
            {
                File.WriteAllText(tempPath, sb.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
            }

            File.Move(tempPath, _filePath, overwrite: true);

            if (!OperatingSystem.IsWindows())
            {
                File.SetUnixFileMode(_filePath, UnixFileMode.UserRead | UnixFileMode.UserWrite);
            }
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                try { File.Delete(tempPath); } catch (IOException) { }
            }
        }
    }

    private static string EscapeTomlString(string value)
    {
        var sb = new StringBuilder(value.Length + 2);
        sb.Append('"');
        foreach (var ch in value)
        {
            switch (ch)
            {
                case '\\': sb.Append("\\\\"); break;
                case '"': sb.Append("\\\""); break;
                case '\r': sb.Append("\\r"); break;
                case '\n': sb.Append("\\n"); break;
                case '\t': sb.Append("\\t"); break;
                default: sb.Append(ch); break;
            }
        }

        sb.Append('"');
        return sb.ToString();
    }
}
