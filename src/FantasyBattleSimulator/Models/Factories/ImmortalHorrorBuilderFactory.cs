using FantasyBattleSimulator.Models.Builders;

namespace FantasyBattleSimulator.Models.Factories;

public class ImmortalHorrorBuilderFactory : ICreatureBilderFactory
{
    public CreatureBuilder Create()
    {
        return new ImmortalHorrorBuilder()
            .SetHealth(4)
            .SetAttack(4);
    }
}