using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class PartyStatusBar : MonoBehaviour {
    const int NUM_FRAMES = 5;
    const float MOVE_DISTANCE = 330;
    public bool animDirection;
    public SingleAnimOverride singleAnimOverride;
    public AudioClip doinkSound;
    public AudioClip shhhSound;
    public float soundPitchMod;
    public Sprite fullSprite;
    public Sprite emptySprite;
    public Sprite deadSprite;
    public List<Image> imageEls;

    public void SetImageEls(Party party) {
        for(int i = 0; i < imageEls.Count; i++){
            if(party.members.ElementAtOrDefault(i) is null)
                imageEls[i].sprite = emptySprite;
            else if(party.members[i].IsFainted())
                imageEls[i].sprite = deadSprite;
            else
                imageEls[i].sprite = fullSprite;
        }
    }

    public void ResetImageEls() {
        var distance = animDirection ? MOVE_DISTANCE : -MOVE_DISTANCE;
        foreach(var imageEl in imageEls){
            var rectTrans = imageEl.GetComponent<RectTransform>();
            rectTrans.position = new(rectTrans.position.x - distance, rectTrans.position.y);
        }
    }

    public IEnumerator SlideInIntro() {
        var distance = animDirection ? MOVE_DISTANCE : -MOVE_DISTANCE;
        singleAnimOverride.PlayAnimation(0);
        yield return new WaitForSeconds(singleAnimOverride.ClipLength);
        foreach(var imageEl in imageEls){
            for(int i = 0; i < NUM_FRAMES; i++){
                var rectTrans = imageEl.GetComponent<RectTransform>();
                rectTrans.position = new(rectTrans.position.x + distance / NUM_FRAMES, rectTrans.position.y);
                yield return new WaitForSeconds(0.1f / NUM_FRAMES);
            }
            var clip = imageEl.sprite == emptySprite ? shhhSound : doinkSound;
            AudioManager.Instance.PlaySoundEffect(clip, 0, soundPitchMod);
        }
    }

    public void SlideIn() {
        singleAnimOverride.PlayAnimation(0);
    }

    public void SlideOut() {
        singleAnimOverride.PlayAnimation(1);
    }
}
