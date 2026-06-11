using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Creatures;

public sealed class AmuletMaster : Creature
{
    public AmuletMaster(ValueHealth health, ValueAttack attack) : base(health, attack) { }

    public override Creature Clone()
    {
        return new AmuletMaster(new ValueHealth(Health.Value), new ValueAttack(Attack.Value));
    }
}
