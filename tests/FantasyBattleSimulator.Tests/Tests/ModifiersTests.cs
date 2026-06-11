using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.Factories;
using FantasyBattleSimulator.Models.Modifiers;
using FantasyBattleSimulator.Models.ValueObjects;
using Xunit;

namespace FantasyBattleSimulator.Tests.Tests;

public sealed class ModifiersTests
{
    [Fact]
    public void MagicShieldTakeDamage_WhenHitTwice_ShouldIgnoreFirstHitAndApplySecond()
    {
        // Arrange
        var factory = new BattleAnalystBuilderFactory();
        Creature analyst = factory.Create().Build();
        int startHealth = analyst.Health.Value;

        Creature shilded = new MagicShield(analyst);

        // Act
        shilded.TakeDamage(new ValueAttack(1));
        int healthAfterFirstHit = shilded.Health.Value;

        shilded.TakeDamage(new ValueAttack(1));
        int healthAfterSecondHit = shilded.Health.Value;

        // Assert
        Assert.Equal(startHealth, healthAfterFirstHit);
        Assert.Equal(startHealth - 1, healthAfterSecondHit);
    }

    [Fact]
    public void AttackMasteryAttacking_WhenApplied_ShouldDealMoreDamageThanBaseAttack()
    {
        // Arrange
        var attackerFactory = new BattleAnalystBuilderFactory();
        var targetFactory = new EvilFighterBuilderFactory();

        Creature baseAttacker = attackerFactory.Create().Build();
        Creature masteryAttacker = new AttackMastery(attackerFactory.Create().Build());

        Creature targetForBase = targetFactory.Create().Build();
        Creature targetForMastery = targetFactory.Create().Build();

        int startHealth = targetForBase.Health.Value;

        // Act
        baseAttacker.AttackCreature(targetForBase);
        masteryAttacker.AttackCreature(targetForMastery);

        int baseDamage = startHealth - targetForBase.Health.Value;
        int masteryDamage = startHealth - targetForMastery.Health.Value;

        // Assert
        Assert.InRange(masteryDamage, baseDamage + 1, int.MaxValue);
    }
}