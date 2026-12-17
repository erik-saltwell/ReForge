using ReScribe.Core.Caching;

namespace ReScribe.Core.Pipeline;

/// <include file="CleanRunner.rescribe.xml" path="doc/members/member[@id='8070aae6214d482e']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="CacheDirectory"><include file="CleanRunner.rescribe.xml" path="doc/members/member[@id='8070aae6214d482e']/documentation/param[@name='CacheDirectory']/*" /></param>
/// <param name="CacheExisted"><include file="CleanRunner.rescribe.xml" path="doc/members/member[@id='8070aae6214d482e']/documentation/param[@name='CacheExisted']/*" /></param>
/// <param name="IncludedStats"><include file="CleanRunner.rescribe.xml" path="doc/members/member[@id='8070aae6214d482e']/documentation/param[@name='IncludedStats']/*" /></param>
public sealed record CleanRunResult(
    string CacheDirectory,
    bool CacheExisted,
    bool IncludedStats);

/// <include file="CleanRunner.rescribe.xml" path="doc/members/member[@id='7dce07f880b747c1']/documentation/*" />
public sealed class CleanRunner
{
    /// <include file="CleanRunner.rescribe.xml" path="doc/members/member[@id='ad0f7a6049e44ae1']/documentation/*" />
    public async Task<CleanRunResult> RunAsync(
        string cacheDirectory,
        bool includeStats = false,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cacheDirectory);

        var fullDir = Path.GetFullPath(cacheDirectory);
        await using var store = await SqliteCacheStore.TryOpenExistingAsync(fullDir, cancellationToken)
            .ConfigureAwait(false);

        if (store is null)
        {
            return new CleanRunResult(fullDir, CacheExisted: false, IncludedStats: includeStats);
        }

        await store.CleanAsync(includeStats, cancellationToken).ConfigureAwait(false);
        return new CleanRunResult(fullDir, CacheExisted: true, IncludedStats: includeStats);
    }
}
