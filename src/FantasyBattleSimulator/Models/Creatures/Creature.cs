using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Creatures;

public abstract class Creature : ICreature
{
    public virtual ValueHealth Health { get; set; } = new ValueHealth(0);

    public virtual bool IsAlive { get; set; } = true;

    public virtual ValueAttack Attack { get; set; } = new ValueAttack(0);

    protected Creature(ValueHealth health, ValueAttack attack)
    {
        Health = health;
        Attack = attack;
    }

    protected Creature() { }

    public virtual void TakeDamage(ValueAttack damage)
    {
        Health = new ValueHealth(Health.Value - damage.Value);

        if (Health.Value <= 0)
        {
            Health = new ValueHealth(0);
            IsAlive = false;
        }
    }

    public virtual void AttackCreature(Creature creature)
    {
        creature.TakeDamage(Attack);
    }

    public abstract Creature Clone();
}