using ReScribe.Core.Models;

namespace ReScribe.Core.Config;

/// <include file="ConfigurationException.rescribe.xml" path="doc/members/member[@id='8a85b2c42e7741d3']/documentation/*" />
public sealed class ConfigurationException : Exception
{
    /// <include file="ConfigurationException.rescribe.xml" path="doc/members/member[@id='7aef8df1c5764707']/documentation/*" />
    public ConfigurationException(
        string message,
        string? filePath = null,
        int? lineNumber = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        FilePath = filePath;
        LineNumber = lineNumber;
    }

    /// <include file="ConfigurationException.rescribe.xml" path="doc/members/member[@id='6c3b536282344afa']/documentation/*" />
    public string DiagnosticId => DiagnosticCatalog.ConfigurationError.Id;

    /// <include file="ConfigurationException.rescribe.xml" path="doc/members/member[@id='c90fb376b730447d']/documentation/*" />
    public string? FilePath { get; }

    /// <include file="ConfigurationException.rescribe.xml" path="doc/members/member[@id='04d1adffe8f846e1']/documentation/*" />
    public int? LineNumber { get; }

    /// <include file="ConfigurationException.rescribe.xml" path="doc/members/member[@id='cf758cf041c744db']/documentation/*" />
    public OperationalError ToOperationalError() =>
        new(DiagnosticId, FilePath, Member: null, Message: FormatMessage());

    /// <include file="ConfigurationException.rescribe.xml" path="doc/members/member[@id='86253699acd54245']/documentation/*" />
    public string FormatMessage() => (FilePath, LineNumber) switch
    {
        (not null, not null) => $"{FilePath}({LineNumber}): {Message}",
        (not null, null) => $"{FilePath}: {Message}",
        _ => Message
    };
}
