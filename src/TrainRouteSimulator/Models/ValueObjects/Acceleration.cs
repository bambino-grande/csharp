namespace TrainRouteSimulator.Models.ValueObjects;

public readonly record struct Acceleration
{
    public decimal Value { get; }

    private Acceleration(decimal value)
    {
        Value = value;
    }

    public static Acceleration Create(decimal value) => new Acceleration(value);

    public static Acceleration Create() => new Acceleration(0);

    public static Acceleration operator +(Acceleration left, Acceleration right)
        => new Acceleration(left.Value + right.Value);

    public static Acceleration operator -(Acceleration left, Acceleration right)
        => new Acceleration(left.Value - right.Value);
}