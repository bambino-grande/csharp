using FantasyBattleSimulator.Models.Creatures;

namespace FantasyBattleSimulator.Models.Spells;

public interface ISpell
{
    Creature Cast(Creature creature);
}