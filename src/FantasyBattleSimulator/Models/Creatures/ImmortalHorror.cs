using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Creatures;

public sealed class ImmortalHorror : Creature
{
    private bool _revival;

    public ImmortalHorror(ValueHealth health, ValueAttack attack) : base(health, attack)
    {
        _revival = false;
    }

    public override void TakeDamage(ValueAttack damage)
    {
        Health = new ValueHealth(Health.Value - damage.Value);

        if (Health.Value <= 0)
        {
            if (!_revival)
            {
                _revival = true;
                Health = new ValueHealth(1);
            }
            else
            {
                IsAlive = false;
                Health = new ValueHealth(0);
            }
        }
        else
        {
            Health = new ValueHealth(Health.Value);
        }
    }

    public override Creature Clone()
    {
        return new ImmortalHorror(new ValueHealth(Health.Value), new ValueAttack(Attack.Value));
    }
}
