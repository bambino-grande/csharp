using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Modifiers;

public sealed class AttackMastery : Creature
{
    private readonly Creature _creature;

    public AttackMastery(Creature creature)
    {
        _creature = creature;
    }

    public override ValueAttack Attack
    {
        get => _creature.Attack;
        set => _creature.Attack = value;
    }

    public override ValueHealth Health
    {
        get => _creature.Health;
        set => _creature.Health = value;
    }

    public override bool IsAlive
    {
        get => _creature.IsAlive;
        set => _creature.IsAlive = value;
    }

    public override void AttackCreature(Creature creature)
    {
        _creature.AttackCreature(creature);
        if (creature.IsAlive)
            _creature.AttackCreature(creature);
    }

    public override void TakeDamage(ValueAttack damage)
    {
        _creature.TakeDamage(damage);
    }

    public override Creature Clone()
    {
        Creature clone = _creature.Clone();
        return new AttackMastery(clone);
    }
}
