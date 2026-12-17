using System.Xml;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using ReScribe.Core.Config;
using ReScribe.Core.Editing;
using ReScribe.Core.Models;
using ReScribe.Core.Workspace;

namespace ReScribe.Core.Sidecars;

/// <include file="SidecarSession.rescribe.xml" path="doc/members/member[@id='cb3af32d8d514f98']/documentation/*" />
internal sealed class SidecarSession
{
    private readonly Dictionary<string, SidecarDocument> _files = new(SidecarPaths.Comparer);
    private readonly HashSet<string> _trackedProjects = new(SidecarPaths.Comparer);
    private readonly ResolvedProjectConfig? _config;
    public Solution Solution { get; private set; }
    public Dictionary<string, string> Written { get; } = new(SidecarPaths.Comparer);

    private SidecarSession(Solution solution, ResolvedProjectConfig? config)
    {
        Solution = solution;
        _config = config;
    }

    public static async Task<SidecarSession> OpenAsync(Solution solution, IEnumerable<DocumentId> targets,
        ResolvedProjectConfig? config, CancellationToken token)
    {
        var selected = targets.ToHashSet();
        var session = new SidecarSession(solution, config);
        // A file-scoped caller's packet may include a contract from another document or project.
        foreach (var doc in solution.Projects.SelectMany(p => p.Documents))
        {
            if (doc.FilePath is not { } path || !path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                continue;
            var text = await doc.GetTextAsync(token);
            var target = selected.Contains(doc.Id);
            if (!target && !text.ToString().Contains(SidecarPaths.Suffix, StringComparison.OrdinalIgnoreCase))
                continue;

            try
            {
                var xmlPath = SidecarPaths.ForSource(path, config);
                var file = new SidecarDocument(path, xmlPath, text);
                var expanded = await file.ExpandAsync(doc, token);
                if (target && !session._files.TryAdd(path, file))
                    throw new InvalidDataException("A documentation file must have a unique project owner.");
                if (!ReferenceEquals(text, expanded))
                    session.Solution = session.Solution.WithDocumentText(doc.Id, expanded);
            }
            catch (Exception ex) when (IsStorageError(ex))
            {
                throw new WorkspaceLoadException($"Cannot load sidecar for '{path}': {ex.Message}", path, ex);
            }
        }
        return session;
    }

    public static bool IsStorageError(Exception ex) => ex is IOException or UnauthorizedAccessException
        or InvalidDataException or XmlException or PostEditVerificationException;

    public FindingItem Locate(FindingItem finding) =>
        _files.TryGetValue(finding.File, out var doc) ? doc.Locate(finding) : finding;

    public async Task<LoadedWorkspace> ExpandedWorkspaceAsync(LoadedWorkspace original, CancellationToken token)
    {
        if (Solution == original.Solution) return original;

        var compilations = new Dictionary<ProjectId, Compilation>();
        var targets = new List<LoadedTargetDocument>();
        foreach (var input in original.TargetDocuments)
        {
            var doc = Solution.GetDocument(input.Document.Id)!;
            var project = doc.Project;
            if (!compilations.TryGetValue(project.Id, out var compilation))
            {
                compilation = (await project.GetCompilationAsync(token))!;
                compilations.Add(project.Id, compilation);
            }
            var tree = (await doc.GetSyntaxTreeAsync(token))!;
            targets.Add(new(input.FilePath, doc, project, compilation, tree, compilation.GetSemanticModel(tree)));
        }

        return new(original.Workspace, Solution, original.Plan, targets, compilations, original.Warnings, original.InfoLogs);
    }

    public async Task<SourceText?> CommitAsync(Document doc, IReadOnlyList<AppliedEdit> edits, CancellationToken token)
    {
        if (doc.FilePath is null || !_files.TryGetValue(doc.FilePath, out var file))
            throw new InvalidDataException($"No physical C# source for '{doc.Name}'.");
        if (edits.Count == 0 && !file.HasContracts && !file.HasInline) return null;

        var output = await file.ProjectAsync(doc, edits, token);
        if (output is null) return null;
        if (output.Xml.Entries.Count > 0 && doc.Project.FilePath is { } project && File.Exists(project) && !_trackedProjects.Contains(project))
        {
            var change = await SidecarBuildInputs.RegisterAsync(project, _config, token);
            if (change is not null) Written[project] = change;
            _trackedProjects.Add(project);
        }
        await file.SaveAsync(output, Written, token);
        return output.NormalizedDocument;
    }
}
