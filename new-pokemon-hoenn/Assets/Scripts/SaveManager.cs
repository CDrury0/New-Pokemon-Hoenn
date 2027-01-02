using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "Reference Objects/SaveManager")]
public class SaveManager : ScriptableObject
{
    public static SaveManager Instance { get; private set; }
    public static SaveData LoadedSave { get; private set; }
    public const string SAVE_VERSION = "0.1";
    public bool obfuscateSave;
    public bool skipSave;

    public void LoadData(){
        if(skipSave)
            return;
            
        try {
            string data = File.ReadAllText(Application.persistentDataPath + "/save.json");
            LoadedSave = JsonUtility.FromJson<SaveData>(data);
        } catch(System.Exception){
            LoadedSave = null;
        }

        if(LoadedSave?.saveVersion != SAVE_VERSION) {
            Debug.LogWarning("Save file version does not match current game save version");
            LoadedSave = null;
        }
    }

    public void SaveData(){
        SaveData saveData = new() {
            saveVersion = SAVE_VERSION,
            currentPosition = new(ReferenceLib.ActiveArea.name, PlayerInput.Instance.playerTransform.position),
            lastHealedPosition = new(ReferenceLib.LastHealPosition.key?.name ?? "null", ReferenceLib.LastHealPosition.value),
            escapePosition = new(ReferenceLib.EscapePosition.key?.name ?? "null", ReferenceLib.EscapePosition.value),
            movementMode = (int)PlayerInput.Instance.movementHandler.MovementMode,
            currentParty = GetSaveablePokemonList(PlayerParty.Party.members),
            boxMons = GetSaveablePokemonList(ReferenceLib.BoxMons),
            dexStatus = ReferenceLib.GlobalDexProgress,
            inventory = GetSerializableInventoryList(PlayerInventory.GetKeyValuePairList()),
            gameAreaEventManifests = GetSerializableEventManifest(),
            playerBadges = ReferenceLib.PlayerBadges.Select((badge) => badge.BadgeName).ToList(),
        };
        
        string data = JsonUtility.ToJson(saveData);
        File.WriteAllText(Application.persistentDataPath + "/save.json", data);
    }

    public static List<DynamicDictionary<string, List<int>>.Entry> GetSerializableEventManifest(){
        List<AreaData> allAreas = Resources.LoadAll<AreaData>(AreaData.RESOURCE_PATH).ToList();
        List<DynamicDictionary<string, List<int>>.Entry> newList = new();
        foreach(AreaData area in allAreas){
            newList.Add(new(area.name, new List<int>(area.eventManifest)));
        }
        return newList;
    }

    public static List<SaveablePokemon> GetSaveablePokemonList(List<Pokemon> party){
        List<SaveablePokemon> newList = new(party.Capacity);
        foreach(var p in party)
            newList.Add(SaveablePokemon.GetSaveablePokemon(p));

        return newList;
    }

    public static List<DynamicDictionary<int, int>.Entry> GetSerializableInventoryList(List<KeyValuePair<ItemData, int>> kvp) {
        List<DynamicDictionary<int, int>.Entry> newList = new(kvp.Count);
        for(int i = 0; i < kvp.Count; i++){
            newList.Add(new(PlayerInventory.GetItemID(kvp[i].Key), kvp[i].Value));
        }
        return newList;
    }

    public void Init(){
        if(Instance != null){
            Debug.LogWarning("Instance of SaveManager already exists");
            return;
        }
        Instance = this;
    }
}
