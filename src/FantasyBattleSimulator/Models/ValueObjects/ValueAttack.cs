namespace FantasyBattleSimulator.Models.ValueObjects;

public sealed record ValueAttack
{
    public int Value { get; }

    public ValueAttack(int value)
    {
        if (value < 0)
            throw new ArgumentException("Attack value cannot be negative");
        Value = value;
    }
}