using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatedSprites : MonoBehaviour
{
    public NPCSprites spritesObj;
    [Tooltip("Controlled via animator controller at runtime")]
    public int state;
    [SerializeField] private SpriteRenderer spriteRenderer;
    List<Sprite> sprites;

    void Update() {
        try{
            spriteRenderer.sprite = sprites[state];
        }
        catch(System.IndexOutOfRangeException){
            Debug.LogWarning(gameObject.name + ": A sprite corresponding to the state set does not exist");
        }
    }

    void Awake() {
        sprites = spritesObj.GetSprites();
    }
}
