using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.ValueObjects;

namespace FantasyBattleSimulator.Models.Builders;

public class BattleAnalystBuilder : CreatureBuilder
{
    protected override Creature CreateCreature(ValueHealth health, ValueAttack attack)
    {
        return new BattleAnalyst(health, attack);
    }
}