namespace TrainRouteSimulator.Models.ValueObjects;

public readonly record struct Time
{
    public decimal Value { get; }

    private Time(decimal value)
    {
        if (value < 0)
            throw new Exception("Time cant be negative.");
        Value = value;
    }

    public static Time Create(decimal value) => new Time(value);

    public static Time Create() => new Time(0);

    public static Time operator +(Time left, Time right)
        => new Time(left.Value + right.Value);
}
