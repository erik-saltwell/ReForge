using System.Reflection;
using ReScribe.Core.Config;
using ReScribe.Core.Editing;

namespace ReScribe.Cli.Skills;

/// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='768e0e754c364044']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="TargetFilePath"><include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='768e0e754c364044']/documentation/param[@name='TargetFilePath']/*" /></param>
/// <param name="Version"><include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='768e0e754c364044']/documentation/param[@name='Version']/*" /></param>
/// <param name="OverwroteExisting"><include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='768e0e754c364044']/documentation/param[@name='OverwroteExisting']/*" /></param>
public sealed record SkillInstallResult(
    string TargetFilePath,
    string Version,
    bool OverwroteExisting);

/// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='bf110bcf059c4530']/documentation/*" />
public static class SkillInstaller
{
    /// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='da84b70f72ef445f']/documentation/*" />
    public const string SkillDirectoryName = "rescribe-review";
    /// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='77f48fc57cd94d9a']/documentation/*" />
    public const string SkillFileName = "SKILL.md";
    private const string ContractsSkill = "rescribe-contracts";
    private const string VersionPlaceholder = "{{RESCRIBE_VERSION}}";

    /// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='9f9cee5ac79d45b0']/documentation/*" />
    public static string GetCliVersion()
    {
        var asm = typeof(SkillInstaller).Assembly;
        var infoVersion = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        if (!string.IsNullOrWhiteSpace(infoVersion))
        {
            var plusIdx = infoVersion.IndexOf('+');
            return plusIdx > 0 ? infoVersion[..plusIdx] : infoVersion;
        }

        return asm.GetName().Version?.ToString(3) ?? "0.1.0";
    }

    /// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='f94c6154d47448ce']/documentation/*" />
    public static string RenderBundledSkillMarkdown(string? versionOverride = null) =>
        RenderSkill(SkillDirectoryName, versionOverride);

    private static string RenderSkill(string skill, string? versionOverride)
    {
        var resourceName = $"ReScribe.Cli.Skills.{skill}.SKILL.md";
        var asm = typeof(SkillInstaller).Assembly;
        using var stream = asm.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"Embedded skill resource '{resourceName}' was not found.");
        using var reader = new StreamReader(stream);
        var template = reader.ReadToEnd();
        var version = string.IsNullOrWhiteSpace(versionOverride) ? GetCliVersion() : versionOverride.Trim();
        return template.Replace(VersionPlaceholder, version, StringComparison.Ordinal);
    }

    /// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='2bbd40991fe0467d']/documentation/*" />
    public static string ResolveInstallFilePath(
        string workspaceRoot,
        bool projectScope,
        string? customBaseDir,
        string? userHomeOverride = null)
    {
        if (projectScope && !string.IsNullOrWhiteSpace(customBaseDir))
        {
            throw new ConfigurationException(
                "Options '--project' and '--path' cannot be combined. Specify either '--project' or '--path DIR'.");
        }

        string baseSkillsDir;
        if (!string.IsNullOrWhiteSpace(customBaseDir))
        {
            baseSkillsDir = Path.IsPathRooted(customBaseDir)
                ? Path.GetFullPath(customBaseDir)
                : Path.GetFullPath(customBaseDir, workspaceRoot);
        }
        else if (projectScope)
        {
            baseSkillsDir = Path.Combine(Path.GetFullPath(workspaceRoot), ".agents", "skills");
        }
        else
        {
            var home = !string.IsNullOrWhiteSpace(userHomeOverride)
                ? Path.GetFullPath(userHomeOverride)
                : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (string.IsNullOrWhiteSpace(home))
            {
                throw new ConfigurationException(
                    "Unable to determine user home directory for default skill install. Pass '--project' or '--path DIR'.");
            }

            baseSkillsDir = Path.Combine(home, ".agents", "skills");
        }

        return Path.Combine(baseSkillsDir, SkillDirectoryName, SkillFileName);
    }

    private static readonly string[] DetectedAgentDirectories = [".claude", ".cursor", ".codex"];

    /// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='8b4b1fe160f04bcf']/documentation/*" />
    public static IReadOnlyList<string> ResolveInstallFilePaths(
        string workspaceRoot,
        bool projectScope,
        string? customBaseDir,
        string? userHomeOverride = null)
    {
        var primary = ResolveInstallFilePath(workspaceRoot, projectScope, customBaseDir, userHomeOverride);
        if (!string.IsNullOrWhiteSpace(customBaseDir))
        {
            return [primary];
        }

        var rootDir = projectScope
            ? Path.GetFullPath(workspaceRoot)
            : !string.IsNullOrWhiteSpace(userHomeOverride)
                ? Path.GetFullPath(userHomeOverride)
                : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        var paths = new List<string> { primary };
        var seen = new HashSet<string>(
            OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal)
        {
            primary
        };

        if (!string.IsNullOrWhiteSpace(rootDir))
        {
            foreach (var agentDir in DetectedAgentDirectories)
            {
                var agentRoot = Path.Combine(rootDir, agentDir);
                if (!Directory.Exists(agentRoot))
                {
                    continue;
                }

                var candidate = Path.Combine(agentRoot, "skills", SkillDirectoryName, SkillFileName);
                if (seen.Add(candidate))
                {
                    paths.Add(candidate);
                }
            }
        }

        return paths;
    }

    /// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='9b72fb5140af4df5']/documentation/*" />
    public static async Task<IReadOnlyList<SkillInstallResult>> InstallAllAsync(
        string workspaceRoot,
        bool projectScope,
        string? customBaseDir,
        string? userHomeOverride = null,
        CancellationToken cancellationToken = default)
    {
        var targets = ResolveInstallFilePaths(workspaceRoot, projectScope, customBaseDir, userHomeOverride);
        var version = GetCliVersion();
        var results = new List<SkillInstallResult>();
        foreach (var skill in new[] { SkillDirectoryName, ContractsSkill })
        {
            var content = RenderSkill(skill, version);
            foreach (var reviewPath in targets)
            {
                var root = Path.GetDirectoryName(Path.GetDirectoryName(reviewPath))!;
                var targetPath = Path.Combine(root, skill, SkillFileName);
                var existed = File.Exists(targetPath);
                await AtomicFileWriter.WriteAtomicAsync(targetPath, content, cancellationToken: cancellationToken)
                    .ConfigureAwait(false);
                results.Add(new SkillInstallResult(targetPath, version, existed));
            }
        }

        return results;
    }

    /// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='d481520ed8eb4a91']/documentation/*" />
    public static async Task<SkillInstallResult> InstallAsync(
        string workspaceRoot,
        bool projectScope,
        string? customBaseDir,
        string? userHomeOverride = null,
        CancellationToken cancellationToken = default)
    {
        var targetPath = ResolveInstallFilePath(workspaceRoot, projectScope, customBaseDir, userHomeOverride);
        var existed = File.Exists(targetPath);
        var dir = Path.GetDirectoryName(targetPath);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        var version = GetCliVersion();
        var content = RenderBundledSkillMarkdown(version);
        await AtomicFileWriter.WriteAtomicAsync(targetPath, content, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        return new SkillInstallResult(targetPath, version, existed);
    }

    /// <include file="SkillInstaller.rescribe.xml" path="doc/members/member[@id='1e721ca732774370']/documentation/*" />
    public static bool IsAnySkillInstalled(string workspaceRoot, string? userHomeOverride = null)
    {
        var fullWorkspace = Path.GetFullPath(workspaceRoot);
        if (HasSkillUnderRoot(fullWorkspace))
        {
            return true;
        }

        var home = !string.IsNullOrWhiteSpace(userHomeOverride)
            ? Path.GetFullPath(userHomeOverride)
            : Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        if (!string.IsNullOrWhiteSpace(home) && HasSkillUnderRoot(home))
        {
            return true;
        }

        return false;
    }

    private static bool HasSkillUnderRoot(string rootDir)
    {
        if (File.Exists(Path.Combine(rootDir, ".agents", "skills", SkillDirectoryName, SkillFileName)))
        {
            return true;
        }

        foreach (var agentDir in DetectedAgentDirectories)
        {
            if (File.Exists(Path.Combine(rootDir, agentDir, "skills", SkillDirectoryName, SkillFileName)))
            {
                return true;
            }
        }

        return false;
    }
}
