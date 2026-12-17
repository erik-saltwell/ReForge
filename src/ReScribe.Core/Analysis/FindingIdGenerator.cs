using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ReScribe.Core.Analysis;

/// <include file="FindingIdGenerator.rescribe.xml" path="doc/members/member[@id='85f341f47c9c4a3d']/documentation/*" />
public static partial class FindingIdGenerator
{
    /// <include file="FindingIdGenerator.rescribe.xml" path="doc/members/member[@id='68ba8399f9a3431d']/documentation/*" />
    public static string NormalizeClaimText(string claimText)
    {
        if (string.IsNullOrWhiteSpace(claimText))
        {
            return string.Empty;
        }

        return WhitespaceRunRegex().Replace(claimText.Trim(), " ");
    }

    /// <include file="FindingIdGenerator.rescribe.xml" path="doc/members/member[@id='fe380fc038514505']/documentation/*" />
    public static string GenerateId(
        string memberDocId,
        string claimText,
        ISet<string>? existingRunIds = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(memberDocId);

        var normalizedClaim = NormalizeClaimText(claimText);
        var input = $"{memberDocId}\0{normalizedClaim}";
        Span<byte> digest = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(input), digest);
        var hex = Convert.ToHexStringLower(digest);

        var shortId = "f-" + hex[..8];
        if (existingRunIds is null)
        {
            return shortId;
        }

        lock (existingRunIds)
        {
            if (existingRunIds.Add(shortId))
            {
                return shortId;
            }

            var extendedId = "f-" + hex[..12];
            existingRunIds.Add(extendedId);
            return extendedId;
        }
    }

    [GeneratedRegex(@"[ \t\r\n]+", RegexOptions.Compiled)]
    private static partial Regex WhitespaceRunRegex();
}
