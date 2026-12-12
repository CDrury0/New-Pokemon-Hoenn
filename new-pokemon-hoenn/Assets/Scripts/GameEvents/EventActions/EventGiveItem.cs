using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventGiveItem : EventAction, IInterruptPlayerMovement
{
    [SerializeField] private bool isHidden;
    [SerializeField] private ItemData item;
    [SerializeField] private int quantity = 1;
    [SerializeField] private GameObject textObj;

    public bool Apply(Vector3 direction, out Vector3 movementOffset) {
        movementOffset = direction;
        return isHidden;
    }

    protected override IEnumerator EventActionLogic(){
        PlayerInventory.AddItem(item, quantity);
        string qtyMsg = quantity == 1 ? string.Empty : quantity + "x ";
        string message = "Player received " + qtyMsg + item.itemName;

        GameObject textObjInstance = Instantiate(textObj);
        yield return StartCoroutine(textObjInstance.GetComponentInChildren<WriteText>().WriteMessageConfirm(message, 2f));
        Destroy(textObjInstance);
    }
}
