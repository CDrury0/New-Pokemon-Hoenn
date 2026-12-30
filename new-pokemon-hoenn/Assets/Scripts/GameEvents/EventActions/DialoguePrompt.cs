using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.UI;
using TMPro;

public class DialoguePrompt : Dialogue {
    public List<DialoguePromptOption> responseOptions;
    public GameObject selectionButtonPrefab;
    bool playerMadeSelection;

    protected override IEnumerator EventActionLogic() {
        playerMadeSelection = false;
        GameObject activeObject = Instantiate(outputObject);
        WriteText textHandler = activeObject.GetComponentInChildren<WriteText>();
        foreach(string s in messages){
            string message = s;
            var tables = GetSenderState()?.Select((val) => val.GetReplaceTable());
            if(tables is not null)
                foreach(var table in tables)
                    foreach(var key in table.Keys)
                        message = message.Replace(key, table[key]);

            if(s == messages[^1]){
                var selectionWrap = GameObject.FindGameObjectWithTag("SelectionWrap");
                foreach(var option in responseOptions){
                    if(option.showIfTrue is not null && !option.showIfTrue.IsConditionTrue())
                        continue;
                        
                    var optionButton = Instantiate(selectionButtonPrefab, selectionWrap.transform);
                    var text = optionButton.GetComponentInChildren<TextMeshProUGUI>().text = option.label;
                    optionButton.GetComponent<Button>().onClick.AddListener(() => {
                        option.state.value = option.newStateVal;
                        playerMadeSelection = true;
                    });
                }
                selectionWrap.GetComponent<Image>().enabled = true;
                yield return StartCoroutine(textHandler.WriteMessageWaitUntil(message, () => playerMadeSelection));
            } else {
                yield return StartCoroutine(textHandler.WriteMessageConfirm(message, confirmationDelaySeconds));
            }
        }
        Destroy(activeObject);
    }
}
