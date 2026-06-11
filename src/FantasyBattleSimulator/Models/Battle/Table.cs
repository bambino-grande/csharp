using FantasyBattleSimulator.Models.Builders;
using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.Factories;
using System.Security.Cryptography;

namespace FantasyBattleSimulator.Models.Battle;

public class Table
{
    private readonly int _maxCopactity = 7;
    private readonly List<Creature> _creatures = new();

    public void AddCreatureFromFactory(ICreatureBilderFactory factory)
    {
        if (_creatures.Count > _maxCopactity)
            throw new Exception("Teable is full");

        CreatureBuilder builder = factory.Create();
        Creature creature = builder.Build();
        _creatures.Add(creature);
    }

    public void AddCreature(Creature creature)
    {
        if (_creatures.Count > _maxCopactity)
            throw new Exception("Teable is full");

        _creatures.Add(creature);
    }

    public Creature? GetAttackCreature()
    {
        var candidates = new List<Creature>();

        foreach (Creature creature in _creatures)
        {
            if (creature.IsAlive && creature.Attack.Value > 0)
                candidates.Add(creature);
        }

        if (candidates.Count == 0)
            return null;

        int index = RandomNumberGenerator.GetInt32(candidates.Count);
        return candidates[index];
    }

    public Creature? GetDefendCreature()
    {
        var candidates = new List<Creature>();

        foreach (Creature creature in _creatures)
        {
            if (creature.IsAlive && creature.Attack.Value > 0)
                candidates.Add(creature);
        }

        if (candidates.Count == 0)
            return null;

        int index = RandomNumberGenerator.GetInt32(candidates.Count);
        return candidates[index];
    }

    public Table CloneForBattle()
    {
        var result = new Table();

        foreach (Creature creature in _creatures)
        {
            Creature newCreature = creature.Clone();
            result.AddCreature(newCreature);
        }

        return result;
    }
}