using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Creatures;

public sealed class BattleAnalyst : Creature
{
    public BattleAnalyst(ValueHealth health, ValueAttack attack) : base(health, attack) { }

    public override void AttackCreature(Creature creature)
    {
        Attack = new ValueAttack(Attack.Value + 2);
        base.AttackCreature(creature);
    }

    public override Creature Clone()
    {
        return new BattleAnalyst(new ValueHealth(Health.Value), new ValueAttack(Attack.Value));
    }
}