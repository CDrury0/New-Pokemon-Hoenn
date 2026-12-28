using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "NPC/NPCSprites")]
public class NPCSprites : ScriptableObject {
    public Sprite upStill;
    public Sprite upStep1;
    public Sprite upStep2;
    public Sprite rightStill;
    public Sprite rightStep1;
    public Sprite rightStep2;
    public Sprite downStill;
    public Sprite downStep1;
    public Sprite downStep2;
    public Sprite leftStill;
    public Sprite leftStep1;
    public Sprite leftStep2;

    public List<Sprite> GetSprites() {
        return new(){
            upStill,
            upStep1,
            upStep2,
            rightStill,
            rightStep1,
            rightStep2,
            downStill,
            downStep1,
            downStep2,
            leftStill,
            leftStep1,
            leftStep2,
        };
    }
}
