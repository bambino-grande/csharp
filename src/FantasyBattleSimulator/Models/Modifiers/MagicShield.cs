using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Modifiers;

public sealed class MagicShield : Creature
{
    private readonly Creature _creature;
    private bool _gotHit = false;

    public MagicShield(Creature creature)
    {
        _creature = creature;
    }

    private MagicShield(Creature creature, bool gotHit)
    {
        _creature = creature;
        _gotHit = gotHit;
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
    }

    public override void TakeDamage(ValueAttack damage)
    {
        if (_gotHit)
            _creature.TakeDamage(damage);
        else
            _gotHit = true;
    }

    public override Creature Clone()
    {
        Creature clone = _creature.Clone();
        return new MagicShield(clone, _gotHit);
    }
}
