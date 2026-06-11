using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Creatures;

public sealed class MimicChest : Creature
{
    public MimicChest(ValueHealth health, ValueAttack attack) : base(health, attack) { }

    public override void AttackCreature(Creature creature)
    {
        Attack = new ValueAttack(Math.Max(Attack.Value, creature.Attack.Value));
        Health = new ValueHealth(Math.Max(Health.Value, creature.Health.Value));
        base.AttackCreature(creature);
    }

    public override Creature Clone()
    {
        return new MimicChest(new ValueHealth(Health.Value), new ValueAttack(Attack.Value));
    }
}
