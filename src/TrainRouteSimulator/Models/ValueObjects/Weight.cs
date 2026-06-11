namespace TrainRouteSimulator.Models.ValueObjects;

public readonly record struct Weight
{
    public decimal Value { get; }

    private Weight(decimal value)
    {
        if (value <= 0)
            throw new Exception("Weight must be positive.");
        Value = value;
    }

    public static Weight Create(decimal value) => new Weight(value);

    public static Weight Create() => new Weight(0);
}