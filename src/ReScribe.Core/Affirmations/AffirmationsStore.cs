using System.Text;
using ReScribe.Core.Analysis;
using ReScribe.Core.Config;
using ReScribe.Core.Editing;
using Tomlyn;
using Tomlyn.Model;

namespace ReScribe.Core.Affirmations;

/// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='a2298bd72e934dc8']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Member"><include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='a2298bd72e934dc8']/documentation/param[@name='Member']/*" /></param>
/// <param name="Claim"><include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='a2298bd72e934dc8']/documentation/param[@name='Claim']/*" /></param>
/// <param name="CodeHash"><include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='a2298bd72e934dc8']/documentation/param[@name='CodeHash']/*" /></param>
/// <param name="Reason"><include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='a2298bd72e934dc8']/documentation/param[@name='Reason']/*" /></param>
public sealed record AffirmationEntry(
    string Member,
    string Claim,
    string CodeHash,
    string? Reason = null);

/// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='eb5a38e291d84890']/documentation/*" />
public sealed class AffirmationsStore
{
    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='702a9e950cae411f']/documentation/*" />
    public const int CurrentSchemaVersion = 1;
    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='f4eaaf430a0b4a6b']/documentation/*" />
    public const string RelativePath = ".rescribe/affirmations.toml";

    private readonly string _filePath;
    private readonly List<AffirmationEntry> _entries;

    private AffirmationsStore(string filePath, List<AffirmationEntry> entries)
    {
        _filePath = Path.GetFullPath(filePath);
        _entries = entries;
        SortInPlace();
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='23af709e8fe64ad9']/documentation/*" />
    public string FilePath => _filePath;

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='a8a220825e9d4dfd']/documentation/*" />
    public bool ExistsOnDisk => File.Exists(_filePath);

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='4dc2ad21d5014e10']/documentation/*" />
    public IReadOnlyList<AffirmationEntry> Entries => _entries;

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='d653b11ec6a64942']/documentation/*" />
    public static string ResolveFilePath(string? configAnchorDirectory, string workspaceRoot)
    {
        var anchor = !string.IsNullOrWhiteSpace(configAnchorDirectory)
            ? configAnchorDirectory
            : workspaceRoot;
        return Path.Combine(Path.GetFullPath(anchor), ".rescribe", "affirmations.toml");
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='7b65a6e0f46f4482']/documentation/*" />
    public static AffirmationsStore Load(string filePath)
    {
        var fullPath = Path.GetFullPath(filePath);
        if (!File.Exists(fullPath))
        {
            return new AffirmationsStore(fullPath, []);
        }

        var content = File.ReadAllText(fullPath, Encoding.UTF8);
        return Parse(content, fullPath);
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='3b6d1d2ae50945a0']/documentation/*" />
    public static AffirmationsStore Parse(string tomlContent, string filePath)
    {
        TomlTable table;
        try
        {
            table = TomlSerializer.Deserialize<TomlTable>(tomlContent)
                ?? throw new ConfigurationException(
                    $"Failed to parse affirmations file '{filePath}': empty TOML document.",
                    filePath);
        }
        catch (ConfigurationException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new ConfigurationException(
                $"Malformed TOML in affirmations file '{filePath}': {ex.Message}",
                filePath);
        }

        if (!table.TryGetValue("schema_version", out var svObj) || svObj is not long sv || sv != CurrentSchemaVersion)
        {
            throw new ConfigurationException(
                $"Unsupported or missing 'schema_version' in '{filePath}'. Expected schema_version = {CurrentSchemaVersion}.",
                filePath);
        }

        foreach (var key in table.Keys)
        {
            if (key is not ("schema_version" or "affirmation"))
            {
                throw new ConfigurationException(
                    $"Unknown top-level key '{key}' in affirmations file '{filePath}'.",
                    filePath);
            }
        }

        var entries = new List<AffirmationEntry>();
        if (table.TryGetValue("affirmation", out var affObj))
        {
            if (affObj is not TomlTableArray arr)
            {
                throw new ConfigurationException(
                    $"'affirmation' in '{filePath}' must be a TOML array of tables ([[affirmation]]).",
                    filePath);
            }

            foreach (var item in arr)
            {
                foreach (var k in item.Keys)
                {
                    if (k is not ("member" or "claim" or "code_hash" or "reason"))
                    {
                        throw new ConfigurationException(
                            $"Unknown key '{k}' in [[affirmation]] entry in '{filePath}'.",
                            filePath);
                    }
                }

                var member = RequireNonEmptyString(item, "member", filePath);
                var claim = RequireNonEmptyString(item, "claim", filePath);
                var codeHash = NormalizeCodeHash(RequireNonEmptyString(item, "code_hash", filePath));
                string? reason = null;
                if (item.TryGetValue("reason", out var reasonObj))
                {
                    if (reasonObj is not string rStr)
                    {
                        throw new ConfigurationException(
                            $"'reason' in [[affirmation]] entry in '{filePath}' must be a string.",
                            filePath);
                    }

                    reason = string.IsNullOrWhiteSpace(rStr) ? null : rStr.Trim();
                }

                entries.Add(new AffirmationEntry(member, FindingIdGenerator.NormalizeClaimText(claim), codeHash, reason));
            }
        }

        return new AffirmationsStore(filePath, entries);
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='49957931b2d24be9']/documentation/*" />
    public bool HasAnyForMember(string memberDocId) =>
        _entries.Any(e => string.Equals(e.Member, memberDocId, StringComparison.Ordinal));

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='35c4736198214646']/documentation/*" />
    public bool IsAffirmed(string memberDocId, string? claimText, string currentCodeHash)
    {
        if (string.IsNullOrWhiteSpace(claimText))
        {
            return false;
        }

        var normalizedClaim = FindingIdGenerator.NormalizeClaimText(claimText);
        var normalizedHash = NormalizeCodeHash(currentCodeHash);

        foreach (var entry in _entries)
        {
            if (string.Equals(entry.Member, memberDocId, StringComparison.Ordinal) &&
                string.Equals(FindingIdGenerator.NormalizeClaimText(entry.Claim), normalizedClaim, StringComparison.Ordinal) &&
                string.Equals(NormalizeCodeHash(entry.CodeHash), normalizedHash, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='94b427c0f9a24273']/documentation/*" />
    public string? GetExpiredAffirmationReason(string memberDocId, string currentCodeHash)
    {
        var normalizedHash = NormalizeCodeHash(currentCodeHash);
        var reasons = new List<string>();

        foreach (var entry in _entries)
        {
            if (!string.Equals(entry.Member, memberDocId, StringComparison.Ordinal))
            {
                continue;
            }

            if (string.Equals(NormalizeCodeHash(entry.CodeHash), normalizedHash, StringComparison.Ordinal))
            {
                continue;
            }

            if (!string.IsNullOrWhiteSpace(entry.Reason))
            {
                reasons.Add($"Previously affirmed claim \"{entry.Claim}\": {entry.Reason}");
            }
        }

        return reasons.Count == 0 ? null : string.Join("\n", reasons);
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='60631793970a49ff']/documentation/*" />
    public void Upsert(AffirmationEntry entry)
    {
        ArgumentNullException.ThrowIfNull(entry);

        var normalizedClaim = FindingIdGenerator.NormalizeClaimText(entry.Claim);
        var normalizedHash = NormalizeCodeHash(entry.CodeHash);
        var trimmedReason = string.IsNullOrWhiteSpace(entry.Reason) ? null : entry.Reason.Trim();
        var canonical = new AffirmationEntry(entry.Member, normalizedClaim, normalizedHash, trimmedReason);

        var existingIdx = _entries.FindIndex(e =>
            string.Equals(e.Member, canonical.Member, StringComparison.Ordinal) &&
            string.Equals(FindingIdGenerator.NormalizeClaimText(e.Claim), canonical.Claim, StringComparison.Ordinal));

        if (existingIdx >= 0)
        {
            _entries[existingIdx] = canonical;
        }
        else
        {
            _entries.Add(canonical);
        }

        SortInPlace();
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='886ab3cb7eda4f57']/documentation/*" />
    public int PruneDeadMembers(Func<string, bool> memberStillExists)
    {
        ArgumentNullException.ThrowIfNull(memberStillExists);
        var before = _entries.Count;
        _entries.RemoveAll(e => !memberStillExists(e.Member));
        return before - _entries.Count;
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='e1a09030951e497c']/documentation/*" />
    public string FormatToml()
    {
        SortInPlace();
        var sb = new StringBuilder();
        sb.Append("schema_version = ").Append(CurrentSchemaVersion).Append('\n');

        foreach (var entry in _entries)
        {
            sb.Append('\n');
            sb.Append("[[affirmation]]\n");
            sb.Append("member = ").Append(EscapeTomlString(entry.Member)).Append('\n');
            sb.Append("claim = ").Append(EscapeTomlString(entry.Claim)).Append('\n');
            sb.Append("code_hash = ").Append(EscapeTomlString(NormalizeCodeHash(entry.CodeHash))).Append('\n');
            if (!string.IsNullOrWhiteSpace(entry.Reason))
            {
                sb.Append("reason = ").Append(EscapeTomlString(entry.Reason)).Append('\n');
            }
        }

        return sb.ToString();
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='97ef8d6da3214693']/documentation/*" />
    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        var dir = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        var content = FormatToml();
        await AtomicFileWriter.WriteAtomicAsync(_filePath, content, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    /// <include file="AffirmationsStore.rescribe.xml" path="doc/members/member[@id='99b13f91a5314021']/documentation/*" />
    public static string NormalizeCodeHash(string rawHash)
    {
        var trimmed = rawHash.Trim();
        return trimmed.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
            ? "sha256:" + trimmed[7..].ToLowerInvariant()
            : "sha256:" + trimmed.ToLowerInvariant();
    }

    private void SortInPlace()
    {
        _entries.Sort((a, b) =>
        {
            var cmp = StringComparer.Ordinal.Compare(a.Member, b.Member);
            return cmp != 0 ? cmp : StringComparer.Ordinal.Compare(a.Claim, b.Claim);
        });
    }

    private static string RequireNonEmptyString(TomlTable table, string key, string filePath)
    {
        if (!table.TryGetValue(key, out var val) || val is not string s || string.IsNullOrWhiteSpace(s))
        {
            throw new ConfigurationException(
                $"Missing or invalid '{key}' in [[affirmation]] entry in '{filePath}'.",
                filePath);
        }

        return s;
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
                case '\b': sb.Append("\\b"); break;
                case '\t': sb.Append("\\t"); break;
                case '\n': sb.Append("\\n"); break;
                case '\f': sb.Append("\\f"); break;
                case '\r': sb.Append("\\r"); break;
                default:
                    if (ch < 0x20)
                    {
                        sb.Append($"\\u{(int)ch:x4}");
                    }
                    else
                    {
                        sb.Append(ch);
                    }

                    break;
            }
        }

        sb.Append('"');
        return sb.ToString();
    }
}
