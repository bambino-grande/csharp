namespace Atm.Domain.ValueObjects;

public sealed record Price
{
    public Price(decimal value)
    {
        Value = value;
    }

    public decimal Value { get; }

    public bool IsPositive => Value > 0m;

    public static Price operator -(Price left, Price right)
        => new(left.Value - right.Value);

    public static Price operator +(Price left, Price right)
        => new(left.Value + right.Value);

    public static bool operator >(Price left, Price right)
        => left.Value > right.Value;

    public static bool operator <(Price left, Price right)
        => left.Value < right.Value;
}
