using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.Modifiers;

namespace FantasyBattleSimulator.Models.ModifierAppliers;

public sealed class AttackMasteryApplier : IModifierApplier
{
    public Creature Apply(Creature creature)
    {
        return new AttackMastery(creature);
    }
}