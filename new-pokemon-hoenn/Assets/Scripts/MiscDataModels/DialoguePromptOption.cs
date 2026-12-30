using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialoguePromptOption {
    public EventCondition showIfTrue;
    public string label;
    public EventState state;
    public int newStateVal;
}
