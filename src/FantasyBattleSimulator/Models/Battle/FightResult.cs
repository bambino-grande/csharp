namespace FantasyBattleSimulator.Models.Battle;

public abstract record FightResult
{
    private FightResult() { }

    public sealed record Win : FightResult;

    public sealed record Lose : FightResult;

    public sealed record Draw : FightResult;
}