namespace Workshop4.Domain.ValueObjects;

public sealed record Quantity
{
    public Quantity(int value)
    {
        if (value <= 0)
            throw new ArgumentException("Quantity must be positive");

        Value = value;
    }

    public int Value { get; }

    public static Quantity operator +(Quantity left, Quantity right) => new(left.Value + right.Value);
}
