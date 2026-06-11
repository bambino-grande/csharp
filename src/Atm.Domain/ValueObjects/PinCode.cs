namespace Atm.Domain.ValueObjects;

public sealed record PinCode
{
    public string Value { get; } = string.Empty;

    public PinCode(string value)
    {
        Value = value;
    }
}
