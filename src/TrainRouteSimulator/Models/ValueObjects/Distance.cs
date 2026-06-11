namespace TrainRouteSimulator.Models.ValueObjects;

public readonly record struct Distance
{
    public decimal Value { get; }

    private Distance(decimal value)
    {
        if (value < 0)
            throw new Exception("Distance cant be negative.");
        Value = value;
    }

    public static Distance Create(decimal value) => new Distance(value);

    public static Distance Create() => new Distance(0);

    public static Distance operator -(Distance left, Distance right)
        => new Distance(left.Value - right.Value);
}
