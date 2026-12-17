using System.Net;
using ReScribe.Core.Models;

namespace ReScribe.Core.Llm;

/// <include file="LlmFailureException.rescribe.xml" path="doc/members/member[@id='1cdb530ea8b04775']/documentation/*" />
public sealed class LlmFailureException : Exception
{
    /// <include file="LlmFailureException.rescribe.xml" path="doc/members/member[@id='c34f0fcc54744332']/documentation/*" />
    public LlmFailureException(
        string message,
        bool isTransient = false,
        HttpStatusCode? statusCode = null,
        TimeSpan? retryAfter = null,
        Exception? innerException = null)
        : base(message, innerException)
    {
        IsTransient = isTransient;
        StatusCode = statusCode;
        RetryAfter = retryAfter;
    }

    /// <include file="LlmFailureException.rescribe.xml" path="doc/members/member[@id='f747b3c31af34b04']/documentation/*" />
    public string DiagnosticId => DiagnosticCatalog.AnalysisOrProviderFailure.Id;

    /// <include file="LlmFailureException.rescribe.xml" path="doc/members/member[@id='77f1f5f2f8b04eef']/documentation/*" />
    public bool IsTransient { get; }

    /// <include file="LlmFailureException.rescribe.xml" path="doc/members/member[@id='cf6725bb960743b2']/documentation/*" />
    public HttpStatusCode? StatusCode { get; }

    /// <include file="LlmFailureException.rescribe.xml" path="doc/members/member[@id='3504503f955040b3']/documentation/*" />
    public TimeSpan? RetryAfter { get; }

    /// <include file="LlmFailureException.rescribe.xml" path="doc/members/member[@id='b3871a18cd2549b1']/documentation/*" />
    public OperationalError ToOperationalError(string? filePath = null, string? memberDocId = null) =>
        new(DiagnosticId, filePath, memberDocId, Message);
}
