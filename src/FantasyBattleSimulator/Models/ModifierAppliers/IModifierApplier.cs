using FantasyBattleSimulator.Models.Creatures;

namespace FantasyBattleSimulator.Models.ModifierAppliers;

public interface IModifierApplier
{
    Creature Apply(Creature creature);
}