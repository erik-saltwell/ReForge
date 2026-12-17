namespace Demo;

/// <summary>Uses the calculator.</summary>
public static class Caller
{
    /// <summary>Gets the first share.</summary>
    /// <returns>The amount.</returns>
    public static decimal First() => PriceCalculator.SplitEvenly(10m, 3)[0];

    /// <summary>Returns a constant.</summary>
    /// <returns>Seven.</returns>
    public static int Unrelated() => 7;
}
