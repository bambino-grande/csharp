using FantasyBattleSimulator.Models.Builders;
using FantasyBattleSimulator.Models.ModifierAppliers;

namespace FantasyBattleSimulator.Models.Factories;

public class AmuletMasterBuilderFactory : ICreatureBilderFactory
{
    public CreatureBuilder Create()
    {
        return new AmuletMasterBuilder()
            .SetHealth(2)
            .SetAttack(5)
            .AddModifier(new AttackMasteryApplier())
            .AddModifier(new MagicShieldApplier());
    }
}