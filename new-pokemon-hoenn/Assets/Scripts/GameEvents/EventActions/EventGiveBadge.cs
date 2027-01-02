using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventGiveBadge : EventAction {
    public GymBadge toGive;
    protected override IEnumerator EventActionLogic() {
        ReferenceLib.PlayerBadges.Add(toGive);
        yield break;
    }
}
