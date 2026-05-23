using UnityEngine;

public class Crystal : InteractiveObject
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
            GameObject.Instantiate(interactiveObjectData.deathBloodParticle, aliveGO.transform.position, interactiveObjectData.deathBloodParticle.transform.rotation);

        }
    }
    protected override void OnDeath()
    {
        // Instantiate and activate death chunk particles
        if (interactiveObjectData.deathChunkParticle != null)
        {

            magicManager.EmitMagic(aliveGO.transform.position, 20.0f);
            Color purpleTint = new Color(0.5f, 0f, 0.5f, 1f); 
            float tintIntensity = 0.5f;
            lightingManager = FindObjectOfType<LightingManager>();
            lightingManager.AdjustGlobalLight(purpleTint, tintIntensity);
            
        }

        // Call base class OnDeath to handle common logic
        base.OnDeath();
    }
    public void Break()
    {
        isFlipped = !isFlipped;
    }

    public void SetFlippedState(bool flipped)
    {
        isFlipped = flipped;
    }

    public override GameObject GetDeathChunkParticle()
    {
        return interactiveObjectData?.deathChunkParticle;
    }
}
