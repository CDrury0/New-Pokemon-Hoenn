using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "NPC/TrainerClass")]
public class TrainerClass : ScriptableObject {
    public string displayName;
    public float moneyMult = 1;
    public Sprite portrait;
    public AudioClip introMusic;
    public AudioClip loopMusic;
}
