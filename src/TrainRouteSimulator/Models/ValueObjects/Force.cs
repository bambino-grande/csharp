namespace TrainRouteSimulator.Models.ValueObjects;

public readonly record struct Force
{
    public decimal Value { get; }

    private Force(decimal value)
    {
        Value = value;
    }

    public static Force Create(decimal value) => new Force(value);

    public static Force Create() => new Force(0);
}