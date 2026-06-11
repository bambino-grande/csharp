using FantasyBattleSimulator.Models.Builders;

namespace FantasyBattleSimulator.Models.Factories;

public class EvilFighterBuilderFactory : ICreatureBilderFactory
{
    public CreatureBuilder Create()
    {
        return new EvilFighterBuilder()
            .SetHealth(6)
            .SetAttack(1);
    }
}
