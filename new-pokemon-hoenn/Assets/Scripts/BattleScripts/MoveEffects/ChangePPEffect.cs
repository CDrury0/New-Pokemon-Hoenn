using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangePPEffect : MoveEffect, ICheckMoveFail
{
    public int ppChange;

    public string CheckMoveFail(BattleTarget user, BattleTarget target, MoveData moveData)
    {
        if(MoveData.GetBaseMove(CombatSystem.MoveRecordList.FindRecordLastUsedBy(target.pokemon)?.moveUsed) == null){
            return MoveData.FAIL;
        }
        return null;
    }

    public override IEnumerator DoEffect(BattleTarget user, BattleTarget target, MoveData moveData) {
        MoveSlot slot = target.pokemon.moves.Find(slot => slot.Move == MoveData.GetBaseMove(CombatSystem.MoveRecordList.FindRecordLastUsedBy(target.pokemon).moveUsed));
        slot.CurrentPP += ppChange;
        string ppMessage = ppChange > 0 ? " gained PP!" : " lost PP!";
        yield return StartCoroutine(CombatLib.Instance.WriteGlobalMessage(target.GetName() + ppMessage));
    }
}
