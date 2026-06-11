using FantasyBattleSimulator.Models.Creatures;
using FantasyBattleSimulator.Models.ModifierAppliers;

namespace FantasyBattleSimulator.Models.Spells;

public sealed class ProtectionAmulet : ISpell
{
    private readonly IModifierApplier _applier;

    public ProtectionAmulet(IModifierApplier applier)
    {
        _applier = applier;
    }

    public Creature Cast(Creature creature)
    {
        return _applier.Apply(creature);
    }
}