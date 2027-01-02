using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SelectMoveMenu : MonoBehaviour
{
    [SerializeField] private SummaryMovePlate[] buttons;

    public void UpdateMenu(Pokemon p, System.Action<int> action){
        for(int i = 0; i < buttons.Length; i++){
            MoveData data = p.moves.ElementAtOrDefault(i)?.Move.GetComponent<MoveData>();
            if(data == null){
                buttons[i].gameObject.SetActive(false);
                continue;
            }
            ICheckMoveItemUse check = InventoryMenu.LoadedItemInstance.GetComponent<ICheckMoveItemUse>();
            if(p.moves[i] == null || !check.CanBeUsed(p, i)){
                buttons[i].button.interactable = false;
            }
            buttons[i].SetMoveInfo(p.moves[i].CurrentPP, p.moves[i].MaxPP, data, p);
            int avoidStupidClosureRule = i;
            buttons[i].button.onClick.AddListener(() => {
                action(avoidStupidClosureRule);
                DestroySelf();
            });
        }
    }

    public void DestroySelf(){
        Destroy(gameObject);
    }
}
