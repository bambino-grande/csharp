using FantasyBattleSimulator.Models.Builders;

namespace FantasyBattleSimulator.Models.Factories;

public class BattleAnalystBuilderFactory : ICreatureBilderFactory
{
    public CreatureBuilder Create()
    {
        return new BattleAnalystBuilder()
            .SetHealth(4)
            .SetAttack(2);
    }
}
