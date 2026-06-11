using FantasyBattleSimulator.Models.Builders;

namespace FantasyBattleSimulator.Models.Factories;

public class MimicChestBuilderFactory : ICreatureBilderFactory
{
    public CreatureBuilder Create()
    {
        return new MimicChestBuilder()
            .SetHealth(1)
            .SetAttack(1);
    }
}
