using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Spells;

public sealed class MagicMirror : ISpell
{
    public Creature Cast(Creature creature)
    {
        ValueAttack temp = creature.Attack;
        creature.Attack = new ValueAttack(creature.Health.Value);
        creature.Health = new ValueHealth(temp.Value);
        return creature;
    }
}