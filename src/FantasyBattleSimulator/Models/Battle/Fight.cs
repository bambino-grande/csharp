using FantasyBattleSimulator.Models.Creatures;

namespace FantasyBattleSimulator.Models.Battle;

public sealed class Fight
{
    private readonly Table _firstPlayerTable;
    private readonly Table _secondPlayerTable;

    public Fight(Table firstPlayerTable, Table secondPlayerTable)
    {
        _firstPlayerTable = firstPlayerTable.CloneForBattle();
        _secondPlayerTable = secondPlayerTable.CloneForBattle();
    }

    public FightResult RunFight()
    {
        bool firstPlayerTurn = true;

        Creature? attackCreature;
        Creature? defendCreature;

        while (true)
        {
            if (firstPlayerTurn)
            {
                attackCreature = _firstPlayerTable.GetAttackCreature();
                defendCreature = _secondPlayerTable.GetDefendCreature();
            }
            else
            {
                attackCreature = _secondPlayerTable.GetAttackCreature();
                defendCreature = _firstPlayerTable.GetDefendCreature();
            }

            if (attackCreature == null && defendCreature == null)
                return new FightResult.Draw();

            if (attackCreature == null)
            {
                firstPlayerTurn = !firstPlayerTurn;
                continue;
            }

            if (defendCreature == null)
            {
                if (firstPlayerTurn)
                    return new FightResult.Win();
                return new FightResult.Lose();
            }

            attackCreature.AttackCreature(defendCreature);
            firstPlayerTurn = !firstPlayerTurn;
        }
    }
}