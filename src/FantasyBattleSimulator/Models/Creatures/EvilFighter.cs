using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Creatures;

public sealed class EvilFighter : Creature
{
    public EvilFighter(ValueHealth health, ValueAttack attack) : base(health, attack) { }

    public override void TakeDamage(ValueAttack damage)
    {
        Health = new ValueHealth(Health.Value - damage.Value);

        if (Health.Value <= 0)
            IsAlive = false;
        else
            Attack = new ValueAttack(Attack.Value * 2);
    }

    public override Creature Clone()
    {
        return new EvilFighter(new ValueHealth(Health.Value), new ValueAttack(Attack.Value));
    }
}
