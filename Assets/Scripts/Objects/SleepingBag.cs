using UnityEngine;

public class SleepingBag : InteractiveObject
{
    
    public override void Awake()
    {
        base.Awake();

        // Initialize components like Core, Animator, etc.
        aliveGO = transform.Find("Alive").gameObject;
        Core = aliveGO.GetComponentInChildren<Core>();
        Core.Initialize(Core);

        anim = aliveGO.GetComponent<Animator>();
        spriteRenderer = aliveGO.GetComponent<SpriteRenderer>();
        HitboxCollider = Core.GetComponentInChildren<BoxCollider2D>();
    }

    public override void Damage(float damage)
    {
        base.Damage(damage);
        if (!isFlipped)
        {
            /*GameObject.Instantiate(interactiveObjectData.deathBloodParticle, aliveGO.transform.position, interactiveObjectData.deathBloodParticle.transform.rotation);
            GameObject.Instantiate(interactiveObjectData.deathChunkParticle, aliveGO.transform.position, interactiveObjectData.deathChunkParticle.transform.rotation);
            
            Destroy(this.gameObject, 0.1f);*/
        }
    }

    public void Break()
    {
        isFlipped = !isFlipped;
    }

    public void SetFlippedState(bool flipped)
    {
        isFlipped = flipped;
    }
}
