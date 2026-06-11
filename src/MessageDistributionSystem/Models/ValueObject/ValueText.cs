namespace MessageDistributionSystem.Models.ValueObject;

public sealed record ValueText
{
    public string Value { get; }

    public ValueText(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Name cannot be empty");

        Value = value;
    }

    public override string ToString() => Value;
}