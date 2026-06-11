namespace Atm.Domain.ValueObjects;

public readonly record struct AccountNumber(long Value)
{
    public static readonly AccountNumber Default = new(default);
}
