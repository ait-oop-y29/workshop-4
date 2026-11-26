namespace Workshop4.Domain.ValueObjects;

public sealed record Price
{
    public Price(decimal value)
    {
        if (value <= 0)
            throw new ArgumentException("Price must be positive");

        Value = value;
    }

    public decimal Value { get; }
}
