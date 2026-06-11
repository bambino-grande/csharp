using FantasyBattleSimulator.Models.Builders;

namespace FantasyBattleSimulator.Models.Factories;

public interface ICreatureBilderFactory
{
    CreatureBuilder Create();
}
