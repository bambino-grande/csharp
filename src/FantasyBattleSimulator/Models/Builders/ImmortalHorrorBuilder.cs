using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Builders;

public class ImmortalHorrorBuilder : CreatureBuilder
{
    protected override Creature CreateCreature(ValueHealth health, ValueAttack attack)
    {
        return new ImmortalHorror(health, attack);
    }
}