using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Event/BadgeCondition")]
public class BadgeCondition : EventCondition {
    public GymBadge badge;
    public override bool IsConditionTrue() {
        return ReferenceLib.PlayerBadges.Contains(badge);
    }
}
