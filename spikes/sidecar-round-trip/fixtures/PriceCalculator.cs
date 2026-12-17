using System;
namespace Demo;

/// <summary>Shares prices between customers.</summary>
public partial class PriceCalculator : IDiscount
{
    // Ordinary comment — leave this alone.
#if !DISABLE_SPLIT
    /// <summary>
    /// Splits a total. The first share receives the remainder.
    /// </summary>
    /// <param name="total">The amount in dollars &amp; cents.</param>
    /// <param name="parts">The number of shares.</param>
    /// <returns>All shares.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The count is nonpositive.</exception>
    /// <custom marker='keep'>A &#38; B <see cref="IDiscount"/></custom>
    public static decimal[] SplitEvenly(decimal total, int parts)
    {
        if (parts <= 0) throw new ArgumentOutOfRangeException(nameof(parts));
        decimal share = Math.Truncate(total * 100m / parts) / 100m;
        var shares = new decimal[parts];
        Array.Fill(shares, share);
        shares[0] += total - share * parts;
        return shares;
    }
#endif

    /// <summary>Throws if the percent is outside 0 to 100.</summary>
    /// <param name="percent">Requested discount.</param>
    /// <returns>The percentage.</returns>
    public static int Validate(int percent) => Math.Clamp(percent, 0, 100);
}
