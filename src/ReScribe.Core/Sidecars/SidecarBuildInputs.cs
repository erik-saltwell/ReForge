using System.Xml.Linq;
using ReScribe.Core.Config;
using ReScribe.Core.Editing;

namespace ReScribe.Core.Sidecars;

internal static class SidecarBuildInputs
{
    // Include only the XML files belonging to this project's source tree. Avoid changing
    // GenerateDocumentationFile or warning policy in the consuming project.
    public static async Task<string?> RegisterAsync(string project, ResolvedProjectConfig? config, CancellationToken token)
    {
        var directory = Path.GetDirectoryName(project)!;
        var inputDirectory = directory;
        if (config?.SidecarDir is { } parallel)
        {
            var configDirectory = SidecarPaths.Root(config);
            var subdirectory = Path.GetRelativePath(configDirectory, directory);
            inputDirectory = subdirectory == ".." || subdirectory.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal)
                ? parallel.Value : Path.GetFullPath(subdirectory, parallel.Value);
        }
        var relative = Path.GetRelativePath(directory, inputDirectory).Replace(Path.DirectorySeparatorChar, '/');
        if (relative.IndexOfAny(['$', '@', '%', '*', '?', ';']) >= 0)
            throw new InvalidDataException($"Cannot safely register MSBuild path '{relative}'.");
        var glob = (relative == "." ? "" : relative + "/") + "**/*" + SidecarPaths.Suffix;
        var text = await File.ReadAllTextAsync(project, token);
        var root = XDocument.Parse(text, LoadOptions.PreserveWhitespace).Root!;
        var ns = root.Name.Namespace;
        if (root.Name.LocalName != "Project")
            throw new InvalidDataException($"Expected a Project element in '{project}'.");
        if (root.Elements(ns + "ItemGroup").Elements(ns + "AdditionalFiles")
            .Any(e => ((string?)e.Attribute("Include"))?.Split(';').Contains(glob, SidecarPaths.Comparer) == true))
            return null;

        var newline = text.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";
        var closing = text.LastIndexOf(root.IsEmpty ? "/>" : "</Project", StringComparison.Ordinal);
        if (closing < 0)
            throw new InvalidDataException($"Cannot locate closing Project element in '{project}'.");
        var item = new XElement("AdditionalFiles", new XAttribute("Include", glob), new XAttribute("Exclude", "@(AdditionalFiles)"));
        var block = $"  <ItemGroup Label=\"ReScribe\">{newline}    {item}{newline}  </ItemGroup>{newline}";
        var result = root.IsEmpty
            ? text[..closing].TrimEnd() + ">" + newline + block + "</Project>" + text[(closing + 2)..]
            : text.Insert(closing, block);
        var parsed = XDocument.Parse(result).Root!;
        if (!parsed.Elements(ns + "ItemGroup").Elements(ns + "AdditionalFiles").Any(e => (string?)e.Attribute("Include") == glob))
            throw new InvalidDataException($"Could not verify the ReScribe build input for '{project}'.");
        if (await File.ReadAllTextAsync(project, token) != text)
            throw new IOException($"Project changed while preparing sidecar inputs in '{project}'.");
        await AtomicFileWriter.WriteAtomicAsync(project, result, cancellationToken: token);
        return result;
    }
}
