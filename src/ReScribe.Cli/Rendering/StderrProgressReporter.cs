using ReScribe.Core.Pipeline;

namespace ReScribe.Cli.Rendering;

/// <include file="StderrProgressReporter.rescribe.xml" path="doc/members/member[@id='7a7d0f36298e4606']/documentation/*" />
public sealed class StderrProgressReporter : IProgressReporter
{
    private const int MaxInlineLength = 72;

    private readonly TextWriter _stderr;
    private readonly bool _enabled;
    private readonly bool _verbose;
    private readonly object _lock = new();
    private int _lastInlineLength;

    /// <include file="StderrProgressReporter.rescribe.xml" path="doc/members/member[@id='97fd39a3fe6d4044']/documentation/*" />
    public StderrProgressReporter(
        TextWriter stderr,
        bool isInteractiveStderr,
        bool noProgress,
        bool quiet,
        int verbosity)
    {
        _stderr = stderr ?? throw new ArgumentNullException(nameof(stderr));
        _verbose = verbosity > 0 && !quiet;
        _enabled = !noProgress && !quiet && isInteractiveStderr;
    }

    /// <include file="StderrProgressReporter.rescribe.xml" path="doc/members/member[@id='3469c41d7ae5407e']/documentation/*" />
    public void ReportStage(string message)
    {
        lock (_lock)
        {
            if (_verbose)
            {
                ClearInlineLineLocked();
                _stderr.WriteLine(message);
                return;
            }

            if (!_enabled)
            {
                return;
            }

            WriteInlineLocked(message);
        }
    }

    /// <include file="StderrProgressReporter.rescribe.xml" path="doc/members/member[@id='0b0e55093e194c8d']/documentation/*" />
    public void ReportMemberProgress(int completed, int total, string memberDocId, bool fromCache)
    {
        lock (_lock)
        {
            if (_verbose)
            {
                ClearInlineLineLocked();
                var cacheTag = fromCache ? " (cache)" : string.Empty;
                _stderr.WriteLine($"[{completed}/{total}] {memberDocId}{cacheTag}");
                return;
            }

            if (!_enabled)
            {
                return;
            }

            var shortName = ShortenMemberName(memberDocId);
            WriteInlineLocked($"Analyzing {completed}/{total}: {shortName}");
        }
    }

    /// <include file="StderrProgressReporter.rescribe.xml" path="doc/members/member[@id='f6a97b173e9a4c5e']/documentation/*" />
    public void Finish()
    {
        lock (_lock)
        {
            ClearInlineLineLocked();
        }
    }

    private void WriteInlineLocked(string text)
    {
        if (text.Length > MaxInlineLength)
        {
            text = text[..(MaxInlineLength - 3)] + "...";
        }

        var pad = Math.Max(0, _lastInlineLength - text.Length);
        _stderr.Write($"\r{text}{(pad > 0 ? new string(' ', pad) : string.Empty)}");
        _stderr.Flush();
        _lastInlineLength = text.Length;
    }

    private void ClearInlineLineLocked()
    {
        if (_lastInlineLength == 0)
        {
            return;
        }

        _stderr.Write("\r" + new string(' ', _lastInlineLength) + "\r");
        _stderr.Flush();
        _lastInlineLength = 0;
    }

    private static string ShortenMemberName(string docId)
    {
        var paren = docId.IndexOf('(');
        var trimmed = paren > 0 ? docId[..paren] : docId;
        var colon = trimmed.IndexOf(':');
        return colon >= 0 && colon + 1 < trimmed.Length ? trimmed[(colon + 1)..] : trimmed;
    }
}
