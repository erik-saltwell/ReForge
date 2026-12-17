namespace Demo;

public partial class PriceCalculator
{
    public static decimal[] SplitEvenly(decimal total) => SplitEvenly(total, 2);

    /// <inheritdoc/>
    public int Discount(int percent) => Validate(percent);
}
