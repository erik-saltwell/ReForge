using ReScribe.Core.Caching;

namespace ReScribe.Core.Pipeline;

/// <include file="StatsRunner.rescribe.xml" path="doc/members/member[@id='1ea7f9ec683e4c95']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="CacheDirectory"><include file="StatsRunner.rescribe.xml" path="doc/members/member[@id='1ea7f9ec683e4c95']/documentation/param[@name='CacheDirectory']/*" /></param>
/// <param name="CacheExisted"><include file="StatsRunner.rescribe.xml" path="doc/members/member[@id='1ea7f9ec683e4c95']/documentation/param[@name='CacheExisted']/*" /></param>
/// <param name="Stats"><include file="StatsRunner.rescribe.xml" path="doc/members/member[@id='1ea7f9ec683e4c95']/documentation/param[@name='Stats']/*" /></param>
public sealed record StatsRunResult(
    string CacheDirectory,
    bool CacheExisted,
    UsageStatsSnapshot Stats);

/// <include file="StatsRunner.rescribe.xml" path="doc/members/member[@id='a10b947edb624258']/documentation/*" />
public sealed class StatsRunner
{
    /// <include file="StatsRunner.rescribe.xml" path="doc/members/member[@id='69c5b62b7e4741dc']/documentation/*" />
    public async Task<StatsRunResult> RunAsync(
        string cacheDirectory,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cacheDirectory);

        var fullDir = Path.GetFullPath(cacheDirectory);
        await using var store = await SqliteCacheStore.TryOpenExistingAsync(fullDir, cancellationToken)
            .ConfigureAwait(false);

        if (store is null)
        {
            return new StatsRunResult(
                fullDir,
                CacheExisted: false,
                new UsageStatsSnapshot(0, 0, 0, 0, 0, 0, 0));
        }

        var snapshot = await store.GetStatsAsync(cancellationToken).ConfigureAwait(false);
        return new StatsRunResult(fullDir, CacheExisted: true, snapshot);
    }
}
