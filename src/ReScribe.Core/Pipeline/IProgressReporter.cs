namespace ReScribe.Core.Pipeline;

/// <include file="IProgressReporter.rescribe.xml" path="doc/members/member[@id='35b88b8b95084cae']/documentation/*" />
public interface IProgressReporter
{
    /// <include file="IProgressReporter.rescribe.xml" path="doc/members/member[@id='cb331c21ea0d4b99']/documentation/*" />
    void ReportStage(string message);

    /// <include file="IProgressReporter.rescribe.xml" path="doc/members/member[@id='7436a689392b4923']/documentation/*" />
    void ReportMemberProgress(int completed, int total, string memberDocId, bool fromCache);

    /// <include file="IProgressReporter.rescribe.xml" path="doc/members/member[@id='dfa864c87b594b33']/documentation/*" />
    void Finish();
}

/// <include file="IProgressReporter.rescribe.xml" path="doc/members/member[@id='f2d3726d81dd4914']/documentation/*" />
public sealed class NullProgressReporter : IProgressReporter
{
    /// <include file="IProgressReporter.rescribe.xml" path="doc/members/member[@id='1a0ffa7f06964118']/documentation/*" />
    public static NullProgressReporter Instance { get; } = new();

    /// <include file="IProgressReporter.rescribe.xml" path="doc/members/member[@id='20381df21e014c77']/documentation/*" />
    public void ReportStage(string message) { }

    /// <include file="IProgressReporter.rescribe.xml" path="doc/members/member[@id='80445688468340bb']/documentation/*" />
    public void ReportMemberProgress(int completed, int total, string memberDocId, bool fromCache) { }

    /// <include file="IProgressReporter.rescribe.xml" path="doc/members/member[@id='d6392da5921d4b9a']/documentation/*" />
    public void Finish() { }
}
