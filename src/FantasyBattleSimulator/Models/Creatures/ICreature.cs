using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Creatures;

public interface ICreature
{
    ValueHealth Health { get; set; }

    bool IsAlive { get; set; }

    ValueAttack Attack { get; set; }

    void TakeDamage(ValueAttack damage);

    void AttackCreature(Creature creature);

    Creature Clone();
}