using ReScribe.Core.Models;

namespace ReScribe.Core.Workspace;

/// <include file="WorkspaceLoadException.rescribe.xml" path="doc/members/member[@id='d790ac7480274f5c']/documentation/*" />
public sealed class WorkspaceLoadException : Exception
{
    /// <include file="WorkspaceLoadException.rescribe.xml" path="doc/members/member[@id='28d5b798bdb74d57']/documentation/*" />
    public WorkspaceLoadException(
        string message,
        string? filePath = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        FilePath = filePath;
    }

    /// <include file="WorkspaceLoadException.rescribe.xml" path="doc/members/member[@id='db2d0aa05d82456f']/documentation/*" />
    public string DiagnosticId => DiagnosticCatalog.WorkspaceLoadFailure.Id;

    /// <include file="WorkspaceLoadException.rescribe.xml" path="doc/members/member[@id='1d15aaf18d754d86']/documentation/*" />
    public string? FilePath { get; }

    /// <include file="WorkspaceLoadException.rescribe.xml" path="doc/members/member[@id='4ce458800ff443c5']/documentation/*" />
    public OperationalError ToOperationalError() =>
        new(DiagnosticId, FilePath, Member: null, Message: Message);
}
