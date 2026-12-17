namespace Demo;

/// <summary>Provides a percentage.</summary>
public interface IDiscount
{
    /// <summary>Gets the discount.</summary>
    /// <param name="percent">Requested percentage.</param>
    /// <returns>The validated percentage.</returns>
    int Discount(int percent);
}
