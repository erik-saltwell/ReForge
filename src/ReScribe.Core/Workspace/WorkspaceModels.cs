using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.MSBuild;

namespace ReScribe.Core.Workspace;

/// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='52a0457a48794d05']/documentation/*" />
public enum WorkspaceLoadMode
{
    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='57393c22c22342a0']/documentation/*" />
    ExplicitProject,
    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='b94074ac4e1f4f86']/documentation/*" />
    ExplicitSolution,
    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='d0c95a7608924fc5']/documentation/*" />
    FullSolution,
    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='730bc49e29224956']/documentation/*" />
    SingleProject,
    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='0bac523df7244ec8']/documentation/*" />
    SubsetSolution
}

/// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='42daf21e47dd4616']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Mode"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='42daf21e47dd4616']/documentation/param[@name='Mode']/*" /></param>
/// <param name="SolutionPath"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='42daf21e47dd4616']/documentation/param[@name='SolutionPath']/*" /></param>
/// <param name="TargetProjectPaths"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='42daf21e47dd4616']/documentation/param[@name='TargetProjectPaths']/*" /></param>
/// <param name="SelectedCsFiles"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='42daf21e47dd4616']/documentation/param[@name='SelectedCsFiles']/*" /></param>
/// <param name="IsFileScoped"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='42daf21e47dd4616']/documentation/param[@name='IsFileScoped']/*" /></param>
public sealed record WorkspaceLoadPlan(
    WorkspaceLoadMode Mode,
    string? SolutionPath,
    IReadOnlyList<string> TargetProjectPaths,
    IReadOnlyList<string> SelectedCsFiles,
    bool IsFileScoped);

/// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='811be25f8f3740b6']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="SolutionPath"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='811be25f8f3740b6']/documentation/param[@name='SolutionPath']/*" /></param>
/// <param name="FileToOwningProjects"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='811be25f8f3740b6']/documentation/param[@name='FileToOwningProjects']/*" /></param>
/// <param name="AmbiguousFiles"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='811be25f8f3740b6']/documentation/param[@name='AmbiguousFiles']/*" /></param>
/// <param name="UnmatchedFiles"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='811be25f8f3740b6']/documentation/param[@name='UnmatchedFiles']/*" /></param>
public sealed record OwnershipResolution(
    string? SolutionPath,
    IReadOnlyDictionary<string, IReadOnlyList<string>> FileToOwningProjects,
    IReadOnlyList<string> AmbiguousFiles,
    IReadOnlyList<string> UnmatchedFiles);

/// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='6a9c5065c9104e36']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="IsRestored"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='6a9c5065c9104e36']/documentation/param[@name='IsRestored']/*" /></param>
/// <param name="MissingAssets"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='6a9c5065c9104e36']/documentation/param[@name='MissingAssets']/*" /></param>
public sealed record RestoreCheckResult(
    bool IsRestored,
    IReadOnlyList<MissingRestoreAsset> MissingAssets);

/// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='c20cd1e784764ec0']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="ProjectPath"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='c20cd1e784764ec0']/documentation/param[@name='ProjectPath']/*" /></param>
/// <param name="ExpectedAssetsPath"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='c20cd1e784764ec0']/documentation/param[@name='ExpectedAssetsPath']/*" /></param>
public sealed record MissingRestoreAsset(
    string ProjectPath,
    string ExpectedAssetsPath);

/// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='a50d0938733f494c']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="FilePath"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='a50d0938733f494c']/documentation/param[@name='FilePath']/*" /></param>
/// <param name="Document"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='a50d0938733f494c']/documentation/param[@name='Document']/*" /></param>
/// <param name="Project"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='a50d0938733f494c']/documentation/param[@name='Project']/*" /></param>
/// <param name="Compilation"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='a50d0938733f494c']/documentation/param[@name='Compilation']/*" /></param>
/// <param name="SyntaxTree"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='a50d0938733f494c']/documentation/param[@name='SyntaxTree']/*" /></param>
/// <param name="SemanticModel"><include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='a50d0938733f494c']/documentation/param[@name='SemanticModel']/*" /></param>
public sealed record LoadedTargetDocument(
    string FilePath,
    Document Document,
    Project Project,
    Compilation Compilation,
    SyntaxTree SyntaxTree,
    SemanticModel SemanticModel);

/// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='c22e271ceb7f4507']/documentation/*" />
public sealed class LoadedWorkspace : IDisposable
{
    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='674911a535e64a9e']/documentation/*" />
    public LoadedWorkspace(
        MSBuildWorkspace workspace,
        Solution solution,
        WorkspaceLoadPlan plan,
        IReadOnlyList<LoadedTargetDocument> targetDocuments,
        IReadOnlyDictionary<ProjectId, Compilation> compilations,
        IReadOnlyList<string> warnings,
        IReadOnlyList<string> infoLogs)
    {
        Workspace = workspace;
        Solution = solution;
        Plan = plan;
        TargetDocuments = targetDocuments;
        Compilations = compilations;
        Warnings = warnings;
        InfoLogs = infoLogs;
    }

    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='682d6afd9fbe4173']/documentation/*" />
    public MSBuildWorkspace Workspace { get; }

    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='9ece17b3c7684733']/documentation/*" />
    public Solution Solution { get; }

    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='a010b5eb6f4546b8']/documentation/*" />
    public WorkspaceLoadPlan Plan { get; }

    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='6243436daa834c86']/documentation/*" />
    public IReadOnlyList<LoadedTargetDocument> TargetDocuments { get; }

    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='d6fe07788f274827']/documentation/*" />
    public IReadOnlyDictionary<ProjectId, Compilation> Compilations { get; }

    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='21f39a0c274243b3']/documentation/*" />
    public IReadOnlyList<string> Warnings { get; }

    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='3b15bb9cc5194d42']/documentation/*" />
    public IReadOnlyList<string> InfoLogs { get; }

    /// <include file="WorkspaceModels.rescribe.xml" path="doc/members/member[@id='c80c1263d78b4a18']/documentation/*" />
    public void Dispose() => Workspace.Dispose();
}
