using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Spells;

public sealed class EndurancePotion : ISpell
{
    public Creature Cast(Creature creature)
    {
        creature.Health = new ValueHealth(creature.Health.Value + 5);
        return creature;
    }
}