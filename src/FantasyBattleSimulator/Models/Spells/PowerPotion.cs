using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Spells;

public sealed class PowerPotion : ISpell
{
    public Creature Cast(Creature creature)
    {
        creature.Attack = new ValueAttack(creature.Attack.Value + 5);
        return creature;
    }
}