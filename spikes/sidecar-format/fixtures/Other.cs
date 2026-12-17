namespace Demo;

public partial class PriceCalculator
{
    /// <inheritdoc/>
    public int Discount(int percent) => Validate(percent);
}
