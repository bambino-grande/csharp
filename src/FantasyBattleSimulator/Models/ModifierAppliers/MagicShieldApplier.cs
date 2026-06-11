using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.Modifiers;

namespace FantasyBattleSimulator.Models.ModifierAppliers;

public sealed class MagicShieldApplier : IModifierApplier
{
    public Creature Apply(Creature creature)
    {
        return new MagicShield(creature);
    }
}