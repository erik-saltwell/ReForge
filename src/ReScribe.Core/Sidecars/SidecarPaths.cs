using ReScribe.Core.Config;

namespace ReScribe.Core.Sidecars;

public static class SidecarPaths
{
    public const string Suffix = ".rescribe.xml";
    internal static readonly StringComparer Comparer = OperatingSystem.IsWindows()
        ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;

    internal static string Root(ResolvedProjectConfig config) =>
        Path.GetDirectoryName(config.TomlConfigPath) ?? config.WorkspaceRoot;

    internal static string ForSource(string source, ResolvedProjectConfig? config)
    {
        if (config?.SidecarDir is { } directory)
            source = Mirror(source, Root(config), directory.Value);

        return Path.ChangeExtension(source, Suffix);
    }

    public static string ResolveInput(string path, string workingDirectory, ResolvedProjectConfig config)
    {
        if (!path.EndsWith(Suffix, StringComparison.OrdinalIgnoreCase))
            return path;

        var xml = Path.GetFullPath(path, workingDirectory);
        if (config.SidecarDir is { } directory)
            xml = Mirror(xml, directory.Value, Root(config));

        return xml[..^Suffix.Length] + ".cs";
    }

    private static string Mirror(string file, string from, string to)
    {
        var relative = Path.GetRelativePath(from, file);
        if (Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new ConfigurationException($"Cannot mirror '{file}' outside '{from}'. Check sidecar_dir and the configuration root.");

        return Path.GetFullPath(relative, to);
    }
}
