using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventSwitch : EventAction, IEventStateSender {
    public EventCondition stateCondition;
    [SerializeField] private List<DynamicDictionary<EventCondition, EventAction>.Entry> conditions;

    public List<T> SendState<T>() where T : class {
        List<T> list = new();
        var state = stateCondition as T;
        if(state is not null)
            list.Add(state);

        return list;
    }

    protected override IEnumerator EventActionLogic() {
        foreach(var condition in conditions){
            if(condition.key.IsConditionTrue()){
                StartCoroutine(condition.value.DoEventAction());
                yield break;
            }
        }
        StartCoroutine(nextEvent.DoEventAction());
    }
}
