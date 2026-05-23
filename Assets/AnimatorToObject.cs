using System.Collections;
using System.Collections.Generic;
using UnityEngine;

    
public class AnimatorToObject : MonoBehaviour
{
    public InteractiveObject parent;
    public void OnFlipAnimationEnd()
    {
        parent = this.GetComponentInParent<InteractiveObject>();
        parent.SetFlip(false);
    }    
    public void OnFlippedEnter()
    {
        parent = this.GetComponentInParent<InteractiveObject>();
        parent.EnableHitbox(true);
    }
}
