using System.Collections.Concurrent;
using Microsoft.Data.Sqlite;

namespace ReScribe.Core.Caching;

/// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='dc749017e9ef4999']/documentation/*" />
public enum CacheAccessMode
{
    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='e136aab59d5f4996']/documentation/*" />
    ReadWrite,
    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='84bc37d4311943b4']/documentation/*" />
    ForceRefresh,
    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='22f43a20e66d405f']/documentation/*" />
    Disabled
}

/// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='817a7a4d48e64876']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="FindingId"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='817a7a4d48e64876']/documentation/param[@name='FindingId']/*" /></param>
/// <param name="MemberDocId"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='817a7a4d48e64876']/documentation/param[@name='MemberDocId']/*" /></param>
/// <param name="ClaimText"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='817a7a4d48e64876']/documentation/param[@name='ClaimText']/*" /></param>
/// <param name="CodeHash"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='817a7a4d48e64876']/documentation/param[@name='CodeHash']/*" /></param>
/// <param name="FilePath"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='817a7a4d48e64876']/documentation/param[@name='FilePath']/*" /></param>
public sealed record PendingFindingRecord(
    string FindingId,
    string MemberDocId,
    string ClaimText,
    string CodeHash,
    string FilePath);

/// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='f23e66d7e85d4645']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="Command"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='f23e66d7e85d4645']/documentation/param[@name='Command']/*" /></param>
/// <param name="FilesChecked"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='f23e66d7e85d4645']/documentation/param[@name='FilesChecked']/*" /></param>
/// <param name="MembersAnalyzed"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='f23e66d7e85d4645']/documentation/param[@name='MembersAnalyzed']/*" /></param>
/// <param name="CacheHits"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='f23e66d7e85d4645']/documentation/param[@name='CacheHits']/*" /></param>
/// <param name="ReviewItems"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='f23e66d7e85d4645']/documentation/param[@name='ReviewItems']/*" /></param>
/// <param name="Completed"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='f23e66d7e85d4645']/documentation/param[@name='Completed']/*" /></param>
public sealed record UsageRunRecord(
    string Command,
    int FilesChecked,
    int MembersAnalyzed,
    int CacheHits,
    int ReviewItems,
    bool Completed);

/// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='eb05942eba8649bc']/documentation/*[not(self::param or self::typeparam)]" />
/// <param name="TotalRuns"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='eb05942eba8649bc']/documentation/param[@name='TotalRuns']/*" /></param>
/// <param name="MembersEvaluated"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='eb05942eba8649bc']/documentation/param[@name='MembersEvaluated']/*" /></param>
/// <param name="CacheHits"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='eb05942eba8649bc']/documentation/param[@name='CacheHits']/*" /></param>
/// <param name="TotalReviewItems"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='eb05942eba8649bc']/documentation/param[@name='TotalReviewItems']/*" /></param>
/// <param name="AffirmationsAccepted"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='eb05942eba8649bc']/documentation/param[@name='AffirmationsAccepted']/*" /></param>
/// <param name="GeneratedDocsTracked"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='eb05942eba8649bc']/documentation/param[@name='GeneratedDocsTracked']/*" /></param>
/// <param name="ManuallyEditedWithoutCodeChange"><include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='eb05942eba8649bc']/documentation/param[@name='ManuallyEditedWithoutCodeChange']/*" /></param>
public sealed record UsageStatsSnapshot(
    long TotalRuns,
    long MembersEvaluated,
    long CacheHits,
    long TotalReviewItems,
    long AffirmationsAccepted,
    long GeneratedDocsTracked,
    long ManuallyEditedWithoutCodeChange)
{
    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='04abc04ca11b494c']/documentation/*" />
    public double CacheHitRate => MembersEvaluated > 0
        ? (double)CacheHits / MembersEvaluated
        : 0.0;

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='8f04927677cd4d29']/documentation/*" />
    public double AvgReviewItemsPerRun => TotalRuns > 0
        ? (double)TotalReviewItems / TotalRuns
        : 0.0;

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='c387deafc6824491']/documentation/*" />
    public double ManualEditRate => GeneratedDocsTracked > 0
        ? (double)ManuallyEditedWithoutCodeChange / GeneratedDocsTracked
        : 0.0;
}

/// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='c7f3dacb6595461b']/documentation/*" />
public sealed class SqliteCacheStore : IAsyncDisposable, IDisposable
{
    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='50e2aeeff2af40b9']/documentation/*" />
    public const string DatabaseFileName = "cache.db";
    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='901c4b68b42c4a75']/documentation/*" />
    public const string GitIgnoreFileName = ".gitignore";
    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='802a6276527c4f51']/documentation/*" />
    public const int CurrentSchemaVersion = 1;
    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='89ac0f0c4fb74dff']/documentation/*" />
    public const string AffirmationsAcceptedCounterKey = "affirmations_accepted";

    private const string SelfIgnoringGitIgnoreContent = "# Automatically created by ReScribe.\n*\n";

    private readonly string _cacheDirectory;
    private readonly string _databasePath;
    private readonly CacheAccessMode _mode;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private readonly ConcurrentDictionary<string, byte> _trackedMemberIds = new(StringComparer.Ordinal);
    private SqliteConnection? _connection;
    private bool _disposed;

    private SqliteCacheStore(string cacheDirectory, CacheAccessMode mode)
    {
        _cacheDirectory = Path.GetFullPath(cacheDirectory);
        _databasePath = Path.Combine(_cacheDirectory, DatabaseFileName);
        _mode = mode;
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='d31c47f41417433c']/documentation/*" />
    public string CacheDirectory => _cacheDirectory;

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='4ef57bf8f956454d']/documentation/*" />
    public string DatabasePath => _databasePath;

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='3fd0df6b59de4f27']/documentation/*" />
    public CacheAccessMode Mode => _mode;

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='d88d12d4f4164dfa']/documentation/*" />
    public static async Task<SqliteCacheStore> OpenAsync(
        string cacheDirectory,
        CacheAccessMode mode = CacheAccessMode.ReadWrite,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cacheDirectory);

        var store = new SqliteCacheStore(cacheDirectory, mode);
        if (mode != CacheAccessMode.Disabled)
        {
            await store.InitializeAsync(cancellationToken).ConfigureAwait(false);
        }

        return store;
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='30e3e9a3bdc04a15']/documentation/*" />
    public static async Task<SqliteCacheStore?> TryOpenExistingAsync(
        string cacheDirectory,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cacheDirectory);

        var fullDir = Path.GetFullPath(cacheDirectory);
        var dbPath = Path.Combine(fullDir, DatabaseFileName);
        if (!File.Exists(dbPath))
        {
            return null;
        }

        var store = new SqliteCacheStore(fullDir, CacheAccessMode.ReadWrite);
        await store.InitializeAsync(cancellationToken).ConfigureAwait(false);
        return store;
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='4e107307652d4082']/documentation/*" />
    public async Task<string?> TryGetCachedAnalysisAsync(
        string cacheKey,
        CancellationToken cancellationToken = default)
    {
        if (_mode != CacheAccessMode.ReadWrite || _connection is null)
        {
            return null;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using var cmd = _connection.CreateCommand();
            cmd.CommandText = "SELECT response_json FROM analysis_cache WHERE cache_key = $key LIMIT 1;";
            cmd.Parameters.AddWithValue("$key", cacheKey);
            var result = await cmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
            return result is string json ? json : null;
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='17d096ad9beb4743']/documentation/*" />
    public async Task PutCachedAnalysisAsync(
        string cacheKey,
        string memberDocId,
        string responseJson,
        CancellationToken cancellationToken = default)
    {
        if (_mode == CacheAccessMode.Disabled || _connection is null)
        {
            return;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using var cmd = _connection.CreateCommand();
            cmd.CommandText = """
                INSERT INTO analysis_cache (cache_key, member_doc_id, response_json, created_utc)
                VALUES ($key, $member, $json, $now)
                ON CONFLICT(cache_key) DO UPDATE SET
                    member_doc_id = excluded.member_doc_id,
                    response_json = excluded.response_json,
                    created_utc = excluded.created_utc;
                """;
            cmd.Parameters.AddWithValue("$key", cacheKey);
            cmd.Parameters.AddWithValue("$member", memberDocId);
            cmd.Parameters.AddWithValue("$json", responseJson);
            cmd.Parameters.AddWithValue("$now", DateTimeOffset.UtcNow.ToString("O"));
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='36ff5df903cd4436']/documentation/*" />
    public async Task UpsertPendingFindingsAsync(
        IEnumerable<PendingFindingRecord> findings,
        CancellationToken cancellationToken = default)
    {
        if (_mode == CacheAccessMode.Disabled || _connection is null)
        {
            return;
        }

        var list = findings.ToList();
        if (list.Count == 0)
        {
            return;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using var tx = (SqliteTransaction)await _connection.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
            await using var cmd = _connection.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = """
                INSERT INTO pending_findings (finding_id, member_doc_id, claim_text, code_hash, file_path, updated_utc)
                VALUES ($id, $member, $claim, $hash, $file, $now)
                ON CONFLICT(finding_id) DO UPDATE SET
                    member_doc_id = excluded.member_doc_id,
                    claim_text = excluded.claim_text,
                    code_hash = excluded.code_hash,
                    file_path = excluded.file_path,
                    updated_utc = excluded.updated_utc;
                """;

            var pId = cmd.Parameters.Add("$id", SqliteType.Text);
            var pMember = cmd.Parameters.Add("$member", SqliteType.Text);
            var pClaim = cmd.Parameters.Add("$claim", SqliteType.Text);
            var pHash = cmd.Parameters.Add("$hash", SqliteType.Text);
            var pFile = cmd.Parameters.Add("$file", SqliteType.Text);
            var pNow = cmd.Parameters.Add("$now", SqliteType.Text);
            var now = DateTimeOffset.UtcNow.ToString("O");

            foreach (var f in list)
            {
                pId.Value = f.FindingId;
                pMember.Value = f.MemberDocId;
                pClaim.Value = f.ClaimText;
                pHash.Value = f.CodeHash;
                pFile.Value = f.FilePath;
                pNow.Value = now;
                await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }

            await tx.CommitAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='6196b5d56dec48a1']/documentation/*" />
    public async Task<IReadOnlyList<PendingFindingRecord>> ResolvePendingFindingAsync(
        string findingIdOrPrefix,
        CancellationToken cancellationToken = default)
    {
        if (_connection is null)
        {
            return [];
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            // Try exact match first.
            var exact = await QueryPendingFindingsAsync(
                "SELECT finding_id, member_doc_id, claim_text, code_hash, file_path FROM pending_findings WHERE finding_id = $val;",
                findingIdOrPrefix,
                cancellationToken).ConfigureAwait(false);
            if (exact.Count > 0)
            {
                return exact;
            }

            // Fall back to unique prefix match.
            return await QueryPendingFindingsAsync(
                "SELECT finding_id, member_doc_id, claim_text, code_hash, file_path FROM pending_findings WHERE finding_id LIKE $val ORDER BY finding_id;",
                findingIdOrPrefix + "%",
                cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='7618d7ad052b41a4']/documentation/*" />
    public async Task RecordUsageRunAsync(UsageRunRecord run, CancellationToken cancellationToken = default)
    {
        if (_mode == CacheAccessMode.Disabled || _connection is null)
        {
            return;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using var cmd = _connection.CreateCommand();
            cmd.CommandText = """
                INSERT INTO usage_runs (command, files_checked, members_analyzed, cache_hits, review_items, completed, timestamp_utc)
                VALUES ($cmd, $files, $members, $hits, $review, $completed, $now);
                """;
            cmd.Parameters.AddWithValue("$cmd", run.Command);
            cmd.Parameters.AddWithValue("$files", run.FilesChecked);
            cmd.Parameters.AddWithValue("$members", run.MembersAnalyzed);
            cmd.Parameters.AddWithValue("$hits", run.CacheHits);
            cmd.Parameters.AddWithValue("$review", run.ReviewItems);
            cmd.Parameters.AddWithValue("$completed", run.Completed ? 1 : 0);
            cmd.Parameters.AddWithValue("$now", DateTimeOffset.UtcNow.ToString("O"));
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='02d6769f50cc4542']/documentation/*" />
    public async Task TrackGeneratedDocAsync(
        string memberDocId,
        string codeHash,
        string writtenDocHash,
        CancellationToken cancellationToken = default)
    {
        if (_mode == CacheAccessMode.Disabled || _connection is null)
        {
            return;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using var cmd = _connection.CreateCommand();
            cmd.CommandText = """
                INSERT INTO generated_doc_tracking (member_doc_id, code_hash, written_doc_hash, manual_edit_count)
                VALUES ($member, $codeHash, $docHash, 0)
                ON CONFLICT(member_doc_id) DO UPDATE SET
                    code_hash = excluded.code_hash,
                    written_doc_hash = excluded.written_doc_hash;
                """;
            cmd.Parameters.AddWithValue("$member", memberDocId);
            cmd.Parameters.AddWithValue("$codeHash", codeHash);
            cmd.Parameters.AddWithValue("$docHash", writtenDocHash);
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            _trackedMemberIds.TryAdd(memberDocId, 0);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='be402db74249464a']/documentation/*" />
    public async Task<bool> CheckAndRecordManualEditAsync(
        string memberDocId,
        string currentCodeHash,
        string currentDocHash,
        CancellationToken cancellationToken = default)
    {
        if (_mode == CacheAccessMode.Disabled || _connection is null || !_trackedMemberIds.ContainsKey(memberDocId))
        {
            return false;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            string? storedCodeHash = null;
            string? storedDocHash = null;

            await using (var selectCmd = _connection.CreateCommand())
            {
                selectCmd.CommandText = """
                    SELECT code_hash, written_doc_hash
                    FROM generated_doc_tracking
                    WHERE member_doc_id = $member
                    LIMIT 1;
                    """;
                selectCmd.Parameters.AddWithValue("$member", memberDocId);
                await using var reader = await selectCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
                if (!await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    return false;
                }

                storedCodeHash = reader.GetString(0);
                storedDocHash = reader.GetString(1);
            }

            if (string.Equals(storedCodeHash, currentCodeHash, StringComparison.Ordinal) &&
                !string.Equals(storedDocHash, currentDocHash, StringComparison.Ordinal))
            {
                await using var updateCmd = _connection.CreateCommand();
                updateCmd.CommandText = """
                    UPDATE generated_doc_tracking
                    SET written_doc_hash = $newDocHash,
                        manual_edit_count = manual_edit_count + 1
                    WHERE member_doc_id = $member;
                    """;
                updateCmd.Parameters.AddWithValue("$newDocHash", currentDocHash);
                updateCmd.Parameters.AddWithValue("$member", memberDocId);
                await updateCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
                return true;
            }

            return false;
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='18a765176d4d44bf']/documentation/*" />
    public async Task IncrementCounterAsync(
        string key,
        long delta = 1,
        CancellationToken cancellationToken = default)
    {
        if (_mode == CacheAccessMode.Disabled || _connection is null)
        {
            return;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using var cmd = _connection.CreateCommand();
            cmd.CommandText = """
                INSERT INTO usage_counters (key, value)
                VALUES ($key, $delta)
                ON CONFLICT(key) DO UPDATE SET value = value + excluded.value;
                """;
            cmd.Parameters.AddWithValue("$key", key);
            cmd.Parameters.AddWithValue("$delta", delta);
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='03db1d7b544c4520']/documentation/*" />
    public async Task<UsageStatsSnapshot> GetStatsAsync(CancellationToken cancellationToken = default)
    {
        if (_connection is null)
        {
            return new UsageStatsSnapshot(0, 0, 0, 0, 0, 0, 0);
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            long totalRuns = 0, membersEvaluated = 0, cacheHits = 0, totalReviewItems = 0;
            await using (var runCmd = _connection.CreateCommand())
            {
                runCmd.CommandText = """
                    SELECT COUNT(*),
                           COALESCE(SUM(members_analyzed), 0),
                           COALESCE(SUM(cache_hits), 0),
                           COALESCE(SUM(review_items), 0)
                    FROM usage_runs;
                    """;
                await using var r = await runCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
                if (await r.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    totalRuns = r.GetInt64(0);
                    membersEvaluated = r.GetInt64(1);
                    cacheHits = r.GetInt64(2);
                    totalReviewItems = r.GetInt64(3);
                }
            }

            long affirmationsAccepted = 0;
            await using (var ctrCmd = _connection.CreateCommand())
            {
                ctrCmd.CommandText = "SELECT value FROM usage_counters WHERE key = $key LIMIT 1;";
                ctrCmd.Parameters.AddWithValue("$key", AffirmationsAcceptedCounterKey);
                var val = await ctrCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
                if (val is long l)
                {
                    affirmationsAccepted = l;
                }
            }

            long tracked = 0, manualEdits = 0;
            await using (var trackCmd = _connection.CreateCommand())
            {
                trackCmd.CommandText = """
                    SELECT COUNT(*), COALESCE(SUM(manual_edit_count), 0)
                    FROM generated_doc_tracking;
                    """;
                await using var r = await trackCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
                if (await r.ReadAsync(cancellationToken).ConfigureAwait(false))
                {
                    tracked = r.GetInt64(0);
                    manualEdits = r.GetInt64(1);
                }
            }

            return new UsageStatsSnapshot(
                totalRuns,
                membersEvaluated,
                cacheHits,
                totalReviewItems,
                affirmationsAccepted,
                tracked,
                manualEdits);
        }
        finally
        {
            _lock.Release();
        }
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='90404ef1e35c4673']/documentation/*" />
    public async Task CleanAsync(bool includeStats = false, CancellationToken cancellationToken = default)
    {
        if (_connection is null)
        {
            return;
        }

        await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await using (var cmd = _connection.CreateCommand())
            {
                cmd.CommandText = includeStats
                    ? """
                      DELETE FROM analysis_cache;
                      DELETE FROM pending_findings;
                      DELETE FROM usage_runs;
                      DELETE FROM generated_doc_tracking;
                      DELETE FROM usage_counters;
                      """
                    : """
                      DELETE FROM analysis_cache;
                      DELETE FROM pending_findings;
                      """;
                await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }

            await using (var vac = _connection.CreateCommand())
            {
                vac.CommandText = "VACUUM;";
                await vac.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }

            if (includeStats)
            {
                _trackedMemberIds.Clear();
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task InitializeAsync(CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(_cacheDirectory);

        var gitIgnorePath = Path.Combine(_cacheDirectory, GitIgnoreFileName);
        if (!File.Exists(gitIgnorePath))
        {
            await File.WriteAllTextAsync(gitIgnorePath, SelfIgnoringGitIgnoreContent, cancellationToken)
                .ConfigureAwait(false);
        }

        var connStr = new SqliteConnectionStringBuilder
        {
            DataSource = _databasePath,
            Mode = SqliteOpenMode.ReadWriteCreate,
            Pooling = false
        }.ToString();

        _connection = new SqliteConnection(connStr);
        await _connection.OpenAsync(cancellationToken).ConfigureAwait(false);

        await using (var pragmaCmd = _connection.CreateCommand())
        {
            pragmaCmd.CommandText = """
                PRAGMA journal_mode = WAL;
                PRAGMA busy_timeout = 5000;
                PRAGMA synchronous = NORMAL;
                """;
            await pragmaCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        long userVersion;
        await using (var verCmd = _connection.CreateCommand())
        {
            verCmd.CommandText = "PRAGMA user_version;";
            userVersion = Convert.ToInt64(await verCmd.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false));
        }

        if (userVersion < CurrentSchemaVersion)
        {
            await using var schemaCmd = _connection.CreateCommand();
            schemaCmd.CommandText = $"""
                CREATE TABLE IF NOT EXISTS analysis_cache (
                    cache_key TEXT PRIMARY KEY,
                    member_doc_id TEXT NOT NULL,
                    response_json TEXT NOT NULL,
                    created_utc TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_analysis_cache_member
                    ON analysis_cache (member_doc_id);

                CREATE TABLE IF NOT EXISTS pending_findings (
                    finding_id TEXT PRIMARY KEY,
                    member_doc_id TEXT NOT NULL,
                    claim_text TEXT NOT NULL,
                    code_hash TEXT NOT NULL,
                    file_path TEXT NOT NULL,
                    updated_utc TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS usage_runs (
                    run_id INTEGER PRIMARY KEY AUTOINCREMENT,
                    command TEXT NOT NULL,
                    files_checked INTEGER NOT NULL,
                    members_analyzed INTEGER NOT NULL,
                    cache_hits INTEGER NOT NULL,
                    review_items INTEGER NOT NULL,
                    completed INTEGER NOT NULL,
                    timestamp_utc TEXT NOT NULL
                );

                CREATE TABLE IF NOT EXISTS generated_doc_tracking (
                    member_doc_id TEXT PRIMARY KEY,
                    code_hash TEXT NOT NULL,
                    written_doc_hash TEXT NOT NULL,
                    manual_edit_count INTEGER NOT NULL
                );

                CREATE TABLE IF NOT EXISTS usage_counters (
                    key TEXT PRIMARY KEY,
                    value INTEGER NOT NULL
                );

                PRAGMA user_version = {CurrentSchemaVersion};
                """;
            await schemaCmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }

        // Preload tracked member IDs so CheckAndRecordManualEditAsync can skip SQLite lock/query
        // for untracked members in O(1) without touching disk.
        await using (var loadTrackedCmd = _connection.CreateCommand())
        {
            loadTrackedCmd.CommandText = "SELECT member_doc_id FROM generated_doc_tracking;";
            await using var reader = await loadTrackedCmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                _trackedMemberIds.TryAdd(reader.GetString(0), 0);
            }
        }
    }

    private async Task<List<PendingFindingRecord>> QueryPendingFindingsAsync(
        string sql,
        string value,
        CancellationToken cancellationToken)
    {
        var results = new List<PendingFindingRecord>();
        await using var cmd = _connection!.CreateCommand();
        cmd.CommandText = sql;
        cmd.Parameters.AddWithValue("$val", value);
        await using var reader = await cmd.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
        while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
        {
            results.Add(new PendingFindingRecord(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4)));
        }

        return results;
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='b893f48985504292']/documentation/*" />
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        if (_connection is not null)
        {
            await _connection.DisposeAsync().ConfigureAwait(false);
            _connection = null;
        }

        _lock.Dispose();
    }

    /// <include file="SqliteCacheStore.rescribe.xml" path="doc/members/member[@id='f2bbd29581ab48b6']/documentation/*" />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _connection?.Dispose();
        _connection = null;
        _lock.Dispose();
    }
}
