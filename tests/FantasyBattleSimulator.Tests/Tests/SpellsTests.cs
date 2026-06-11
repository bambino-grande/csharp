using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.Factories;
using FantasyBattleSimulator.Models.ModifierAppliers;
using FantasyBattleSimulator.Models.Spells;
using FantasyBattleSimulator.Models.ValueObjects;
using Xunit;

namespace FantasyBattleSimulator.Tests.Tests;

public sealed class SpellsTests
{
    [Fact]
    public void PowerPotion_WhenApplied_ShouldIncreaseAttackByFiveAndNotChangeHealth()
    {
        // Arrange
        var factory = new BattleAnalystBuilderFactory();
        Creature creature = factory.Create().Build();

        int startHealth = creature.Health.Value;
        int startAttack = creature.Attack.Value;

        var power = new PowerPotion();

        // Act
        Creature result = power.Cast(creature);

        // Assert
        Assert.Equal(startAttack + 5, result.Attack.Value);
        Assert.Equal(startHealth, result.Health.Value);
    }

    [Fact]
    public void EndurancePotion_WhenApplied_ShouldIncreaseHealthByFiveAndNotChangeAttack()
    {
        // Arrange
        var factory = new BattleAnalystBuilderFactory();
        Creature creature = factory.Create().Build();

        int startHealth = creature.Health.Value;
        int startAttack = creature.Attack.Value;

        var endurance = new EndurancePotion();

        // Act
        Creature result = endurance.Cast(creature);

        // Assert
        Assert.Equal(startHealth + 5, result.Health.Value);
        Assert.Equal(startAttack, result.Attack.Value);
    }

    [Fact]
    public void MagicMirror_WhenApplied_ShouldSwapAttackAndHealth()
    {
        // Arrange
        var factory = new BattleAnalystBuilderFactory();
        Creature creature = factory.Create().Build();

        int startHealth = creature.Health.Value;
        int startAttack = creature.Attack.Value;

        var mirror = new MagicMirror();

        // Act
        Creature result = mirror.Cast(creature);

        // Assert
        Assert.Equal(startAttack, result.Health.Value);
        Assert.Equal(startHealth, result.Attack.Value);
    }

    [Fact]
    public void ProtectionAmulet_WhenUsingMagicShieldApplier_ShouldBlockFirstDamage()
    {
        // Arrange
        var factory = new BattleAnalystBuilderFactory();
        Creature creature = factory.Create().Build();

        int startHealth = creature.Health.Value;

        var amulet = new ProtectionAmulet(new MagicShieldApplier());

        // Act
        Creature result = amulet.Cast(creature);

        result.TakeDamage(new ValueAttack(3));
        int healthAfterFirstHit = result.Health.Value;

        result.TakeDamage(new ValueAttack(3));
        int healthAfterSecondHit = result.Health.Value;

        // Assert
        Assert.Equal(startHealth, healthAfterFirstHit);
        Assert.Equal(startHealth - 3, healthAfterSecondHit);
    }
}