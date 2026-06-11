using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.Factories;
using FantasyBattleSimulator.Models.ValueObjects;
using Xunit;

namespace FantasyBattleSimulator.Tests.Tests;

public sealed class CreaturesTests
{
    [Fact]
    public void BattleAnalystAttacking_WhenAttackingEnemy_ShouldIncreaseAttackByTwoAndDealExtraDamage()
    {
        // Arrange
        var analystFactory = new BattleAnalystBuilderFactory();
        var fighterFactory = new EvilFighterBuilderFactory();

        Creature analyst = analystFactory.Create().Build();
        Creature fighter = fighterFactory.Create().Build();

        int fightStartHealth = fighter.Health.Value;
        int analystStartAttack = analyst.Attack.Value;

        // Act
        analyst.AttackCreature(fighter);

        // Assert
        Assert.Equal(analystStartAttack + 2, analyst.Attack.Value);
        Assert.Equal(fightStartHealth - (analystStartAttack + 2), fighter.Health.Value);
    }

    [Fact]
    public void EvilFighterTakingDamage_WhenDamageIsNonLethal_ShouldReduceHealthAndDoubleAttack()
    {
        // Arrange
        var factory = new EvilFighterBuilderFactory();
        Creature fighter = factory.Create().Build();

        int startHealth = fighter.Health.Value;
        int startAttack = fighter.Attack.Value;

        // Act
        fighter.TakeDamage(new ValueAttack(3));

        // Assert
        Assert.Equal(startHealth - 3, fighter.Health.Value);
        Assert.Equal(startAttack * 2, fighter.Attack.Value);
    }

    [Fact]
    public void MimicChestAttacking_WhenAttackingEnemy_ShouldAdoptMaxStatsBeforeDamage()
    {
        // Arrange
        var mimicFactory = new MimicChestBuilderFactory();
        var fighterFactory = new EvilFighterBuilderFactory();

        Creature mimic = mimicFactory.Create().Build();
        Creature fighter = fighterFactory.Create().Build();

        int fighterStartHealth = fighter.Health.Value;
        int fighterStartAttack = fighter.Attack.Value;
        int mimicStartHealth = mimic.Health.Value;
        int mimicStartAttack = mimic.Attack.Value;

        // Act
        mimic.AttackCreature(fighter);

        // Assert
        Assert.Equal(Math.Max(mimicStartHealth, fighterStartHealth), mimic.Health.Value);
        Assert.Equal(Math.Max(mimicStartAttack, fighterStartAttack), mimic.Attack.Value);
    }

    [Fact]
    public void ImmortalHorrorTakingDamage_WhenFirstHitIsLethal_ShouldReviveWithOneHealthAndSecondHitShouldKill()
    {
        // Arrange
        var factory = new ImmortalHorrorBuilderFactory();
        Creature immortalHorror = factory.Create().Build();

        int startHealth = immortalHorror.Health.Value;

        // Act
        immortalHorror.TakeDamage(new ValueAttack(1000000000));

        // Assert
        Assert.Equal(1, immortalHorror.Health.Value);

        // Act
        immortalHorror.TakeDamage(new ValueAttack(1000000000));

        // Assert
        Assert.Equal(0, immortalHorror.Health.Value);
    }

    [Fact]
    public void AmuletMasterTakingDamage_WhenFirstHitApplied_ShouldIgnoreDamage()
    {
        // Arrange
        var factory = new AmuletMasterBuilderFactory();
        Creature amuletMaster = factory.Create().Build();

        int startHealth = amuletMaster.Health.Value;
        int startAttack = amuletMaster.Attack.Value;

        // Act
        amuletMaster.TakeDamage(new ValueAttack(5));

        // Assert
        Assert.Equal(2, amuletMaster.Health.Value);
        Assert.Equal(5, amuletMaster.Attack.Value);
    }

    [Fact]
    public void AmuletMasterFactoryCreate_WhenCalled_ShouldReturnCreatureWithConfiguredStats()
    {
        // Arrange
        var factory = new AmuletMasterBuilderFactory();

        // Act
        Creature amuletMaster = factory.Create().Build();

        // Assert
        Assert.Equal(2, amuletMaster.Health.Value);
        Assert.Equal(5, amuletMaster.Attack.Value);
    }

    [Fact]
    public void CreatureClone_WhenCalled_ShouldProduceIndependentCopy()
    {
        // Arrange
        var factory = new BattleAnalystBuilderFactory();
        Creature creature = factory.Create().Build();

        int startHealth = creature.Health.Value;
        int startAttack = creature.Attack.Value;

        // Act
        Creature clone = creature.Clone();
        clone.TakeDamage(new ValueAttack(1));

        // Assert
        Assert.Equal(startHealth, creature.Health.Value);
        Assert.Equal(startAttack, creature.Attack.Value);
        Assert.Equal(startHealth - 1, clone.Health.Value);
        Assert.Equal(startAttack, clone.Attack.Value);
        Assert.NotSame(creature, clone);
    }
}