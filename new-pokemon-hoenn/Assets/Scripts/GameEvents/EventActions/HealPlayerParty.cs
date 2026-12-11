using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealPlayerParty : EventAction
{
    [SerializeField] private bool setLastHealPosition;

    protected override IEnumerator EventActionLogic(){
        foreach (Pokemon p in PlayerParty.Party.members){
            p.HealComplete();
        }
        if(setLastHealPosition)
            ReferenceLib.SetLastHealPosition();

        yield break;
    }
}
