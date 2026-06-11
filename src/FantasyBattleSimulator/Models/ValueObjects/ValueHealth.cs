namespace FantasyBattleSimulator.Models.ValueObjects;

public sealed record ValueHealth
{
    public int Value { get; }

    public ValueHealth(int value)
    {
        Value = value;
    }
}