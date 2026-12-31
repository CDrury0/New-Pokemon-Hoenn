using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventGivePlayerPokemon : EventAction {
    public PokemonDefault toGive;
    public GameObject outputObject;
    protected override IEnumerator EventActionLogic() {
        GameObject activeObject = Instantiate(outputObject);
        WriteText textHandler = activeObject.GetComponentInChildren<WriteText>();

        var newMon = new Pokemon(toGive, 5);
        yield return StartCoroutine(textHandler.WriteMessageConfirm("Player received " + newMon.nickName, 1));
        if(!PlayerParty.Party.IsFull()){
            PlayerParty.Party.members.Add(newMon);
        } else {
            ReferenceLib.BoxMons.Add(newMon);
            yield return StartCoroutine(textHandler.WriteMessageConfirm(newMon.nickName + " was sent to the PC", 1));
        }
        Destroy(activeObject);
    }
}
