using System;
namespace Demo;

/// <include file="PriceCalculator.rescribe.xml" path="doc/members/member[@id='245d3fa0a4']/documentation/*" />
public partial class PriceCalculator : IDiscount
{
    // Ordinary comment — leave this alone.
#if !DISABLE_SPLIT
    /// <include file="PriceCalculator.rescribe.xml" path="doc/members/member[@id='4ba296f805']/documentation/*" />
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

    /// <include file="PriceCalculator.rescribe.xml" path="doc/members/member[@id='123f399853']/documentation/*" />
    public static decimal[] SplitEvenly(decimal total) => SplitEvenly(total, 2);

    /// <include file="PriceCalculator.rescribe.xml" path="doc/members/member[@id='c828a6a2a4']/documentation/*" />
    public static T? Swap<T>(ref T? item, T? next = null) where T : class
    {
        T? old = item;
        item = next;
        return old;
    }

    /// <include file="PriceCalculator.rescribe.xml" path="doc/members/member[@id='48592df3d8']/documentation/*" />
    public static int Validate(int percent) => Math.Clamp(percent, 0, 100);
}
