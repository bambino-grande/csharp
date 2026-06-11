namespace TrainRouteSimulator.Models.ValueObjects;

public readonly record struct Speed
{
    public decimal Value { get; }

    private Speed(decimal value)
    {
        if (value < 0)
            throw new Exception("Speed cant be negative.");
        Value = value;
    }

    public static Speed Create(decimal value) => new Speed(value);

    public static Speed Create() => new Speed(0);

    public static Speed operator +(Speed left, Speed right)
        => new Speed(left.Value + right.Value);

    public static bool operator >(Speed left, Speed right)
        => left.Value > right.Value;

    public static bool operator <(Speed left, Speed right)
        => left.Value < right.Value;
}
