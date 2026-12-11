using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemRestorePP : ItemEffect, ICheckMoveItemUse
{
    [SerializeField] private int amountRestored;

    public bool CanBeUsed(Pokemon p, int move){
        return p.moves[move].CurrentPP < p.moves[move].MaxPP;
    }

    public override bool CanEffectBeUsed(Pokemon p) {
        for(int i = 0; i < p.moves.Count; i++){
            if(CanBeUsed(p, i)){
                return true;
            }
        }
        return false;
    }

    protected override IEnumerator ItemEffectImplementation(Pokemon p, BattleHUD hudObj, Func<string, IEnumerator> messageOutput, int whichMove) {
        message = "PP was restored";
        if(whichMove != -1){
            p.moves[whichMove].CurrentPP += amountRestored;
            yield break;
        }
        //if the move index is -1, restore PP for all moves
        for(int i = 0; i < p.moves.Count; i++){
            p.moves[whichMove].CurrentPP += amountRestored;
        }
    }
}
