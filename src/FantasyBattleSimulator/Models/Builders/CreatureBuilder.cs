using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.ModifierAppliers;
using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Builders;

public abstract class CreatureBuilder
{
    protected ValueHealth? HealthValue { get; private set; }

    protected ValueAttack? AttackValue { get; private set; }

    private readonly List<IModifierApplier> _modifiers = new();

    public virtual CreatureBuilder SetHealth(int health)
    {
        HealthValue = new ValueHealth(health);
        return this;
    }

    public virtual CreatureBuilder SetAttack(int attack)
    {
        AttackValue = new ValueAttack(attack);
        return this;
    }

    public virtual CreatureBuilder AddModifier(IModifierApplier modifier)
    {
        _modifiers.Add(modifier);
        return this;
    }

    public Creature Build()
    {
        if (HealthValue is null || AttackValue is null)
            throw new InvalidOperationException("Health or Attack is not set.");

        Creature creature = CreateCreature(HealthValue, AttackValue);

        foreach (IModifierApplier modifier in _modifiers)
        {
            creature = modifier.Apply(creature);
        }

        return creature;
    }

    protected abstract Creature CreateCreature(ValueHealth health, ValueAttack attack);
}