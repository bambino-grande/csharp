using FantasyBattleSimulator.Models.Battle;
using FantasyBattleSimulator.Models.Factories;
using Xunit;

namespace FantasyBattleSimulator.Tests.Tests;

public sealed class BattleTests
{
    [Fact]
    public void RunFight_WhenBothTablesAreEmpty_ShouldReturnDraw()
    {
        // Arrange
        var fristTable = new Table();
        var secondTable = new Table();
        var fight = new Fight(fristTable, secondTable);

        // Act
        FightResult result = fight.RunFight();

        // Assert
        Assert.IsType<FightResult.Draw>(result);
    }

    [Fact]
    public void RunFight_WhenOnlyFirstTableHasCreature_ShouldReturnWin()
    {
        // Arrange
        var fristTable = new Table();
        var secondTable = new Table();

        var factory = new BattleAnalystBuilderFactory();
        fristTable.AddCreatureFromFactory(factory);

        var fight = new Fight(fristTable, secondTable);

        // Act
        FightResult result = fight.RunFight();

        // Assert
        Assert.IsType<FightResult.Win>(result);
    }

    [Fact]
    public void RunFight_WhenFirstTableIsStronger_ShouldReturnWin()
    {
        // Arrange
        var fristTable = new Table();
        var secondTable = new Table();

        var analystFactory = new BattleAnalystBuilderFactory();
        var fighterFactory = new EvilFighterBuilderFactory();

        fristTable.AddCreatureFromFactory(analystFactory);
        fristTable.AddCreatureFromFactory(analystFactory);

        secondTable.AddCreatureFromFactory(fighterFactory);

        var fight = new Fight(fristTable, secondTable);

        // Act
        FightResult result = fight.RunFight();

        // Assert
        Assert.IsType<FightResult.Win>(result);
    }
}