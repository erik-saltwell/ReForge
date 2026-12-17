namespace ReScribe.Core.Context;

/// <include file="TokenBudgetEstimator.rescribe.xml" path="doc/members/member[@id='5910567a70f2469c']/documentation/*" />
public static class TokenBudgetEstimator
{
    /// <include file="TokenBudgetEstimator.rescribe.xml" path="doc/members/member[@id='69e5df30fc3347dd']/documentation/*" />
    public const int DefaultSoftTokenTarget = 4_000;
    /// <include file="TokenBudgetEstimator.rescribe.xml" path="doc/members/member[@id='de5ac7500f464cb9']/documentation/*" />
    public const int DefaultHardTokenCap = 6_000;
    /// <include file="TokenBudgetEstimator.rescribe.xml" path="doc/members/member[@id='3f877f5c7e4c4178']/documentation/*" />
    public const int DefaultMaxDepth = 3;

    /// <include file="TokenBudgetEstimator.rescribe.xml" path="doc/members/member[@id='28d88a8c237c470d']/documentation/*" />
    public static int EstimateTokens(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return 0;
        }

        // Conservative ~3.5 chars per token: ceil(len * 2 / 7).
        return (int)((text.Length * 2L + 6L) / 7L);
    }
}
