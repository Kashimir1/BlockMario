using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InteractiveObject : GameEntityBase, IDamageable
{
    public bool isFlipped = false;
    public Vector2? linkedGatePosition;
    protected new bool isDead;
    public BoxCollider2D hitBox;
    
    public bool isKnockbackActive;
    private float knockbackStartTime;
    private int originalFacingDirection;
    private float maxKnockbackTime;
    private float invuTime = 0.2f;
    protected int requiredHits = 1;

    public D_InteractiveObject interactiveObjectData;
    
    public override void Start()
    {
        base.Start();
    }

    public override void Awake()
    {
        base.Awake();
        prefabName = interactiveObjectData.prefabName;
        requiredHits = interactiveObjectData.requiredHits;
        Transform aliveTransform = transform.Find("Alive");
        if (aliveTransform == null)
        {
            Debug.LogError("Alive object not found in " + gameObject.name);
            return;
        }

        aliveGO = aliveTransform.gameObject;

        // Check if Core exists under Alive
        Core = aliveGO.GetComponentInChildren<Core>();
        hitBox = Core.Combat.GetComponentInChildren<BoxCollider2D>();
        if (Core == null)
        {
            Debug.LogError("Core component not found in " + aliveGO.name);
            return;
        }

        Core.Initialize(Core);

        // Check if Animator exists under Alive
        anim = aliveGO.GetComponent<Animator>();
        if (anim == null)
        {
            Debug.LogError("Animator component not found in " + aliveGO.name);
            return;
        }

        // Check if SpriteRenderer exists under Alive
        spriteRenderer = aliveGO.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component not found in " + aliveGO.name);
            return;
        }

        // Check if BoxCollider2D exists under Core
        HitboxCollider = Core.GetComponentInChildren<BoxCollider2D>();
        if (HitboxCollider == null)
        {
            Debug.LogError("BoxCollider2D component not found in Core under " + aliveGO.name);
            return;
        }
    }

    public override void Update()
    {
        base.Update();
        Core.LogicUpdate();
        if(isKnockbackActive)
        {
            //CheckKnockback();
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
    }

    public override void Damage(float amount)
    {        
        if (isDead) return;
            requiredHits--;
        if (requiredHits > 0)
        {
            GameObject.Instantiate(interactiveObjectData.deathBloodParticle, aliveGO.transform.position, interactiveObjectData.deathBloodParticle.transform.rotation);
            StartCoroutine(EnemyInvu());
        } 
        else 
        {
            isDead = true;
            Die();
        }
    }

    public new void Die()  // Use new keyword to hide the base class method
    {
        OnDeath();
    }

    protected override void OnDeath()
    {
        // Instantiate and activate death chunk particles
        if (interactiveObjectData.deathChunkParticle != null)
        {
            Instantiate(interactiveObjectData.deathChunkParticle, aliveGO.transform.position, Quaternion.identity);
            
            Destroy(this.gameObject, 0.1f);
        }

        // Call base class OnDeath to handle common logic
  
    }

    // Implementation of IDamageable interface methods
    public Entity GetEntity(IDamageable damageable)
    {
        // InteractiveObject might not represent an Entity, so return null or handle appropriately.
        return null;
    }

    public Player GetPlayer(IDamageable damageable)
    {
        // InteractiveObject might not represent a Player, so return null or handle appropriately.
        return null;
    }

    public InteractiveObject GetInteractiveObject(IDamageable damageable)
    {
        return this;
    }

    public bool IsPlayer()
    {
        return false;
    }

    public bool IsEnemy()
    {
        return false;
    }

    public bool IsInteractiveObject()
    {
        return true;
    }

    public Core GetCore(IDamageable damageable)
    {
        return Core;  // Assuming Core is inherited from GameEntityBase
    }

    public bool IsAlive()
    {
        // If InteractiveObject can be "alive" or "dead", implement the logic here.
        // For simplicity, let's assume it's always "alive" unless you implement health logic.
        return !isDead;
    }

    // Implementation of the abstract method from GameEntityBase
    public override void EnemyDetected(Collider2D collision)
    {
        // InteractiveObject-specific logic for detecting enemies can go here.
        // If it's not relevant for this object, you can leave this method empty.
    }
    
    public override void AddToDetected(Collider2D collision)
    {

    }

    public override void RemoveFromDetected(Collider2D collision)
    {
        
    }

    protected IEnumerator EnemyInvu()
    {
        HitboxCollider.enabled = false;

        float elapsedTime = 0f;
        while (elapsedTime < invuTime)
        {
            yield return new WaitForSeconds(0.1f);
            elapsedTime += 0.1f;
        }

        HitboxCollider.enabled = true;
    }

    public void SetFlip(bool flip) 
    {
        anim.SetBool("flip", flip);
    }

    public void EnableHitbox(bool enable) 
    {
        hitBox.enabled = enable;
    }
    public override GameObject GetDeathChunkParticle()
    {
        // Return the appropriate prefab for this object
        return interactiveObjectData?.deathChunkParticle; // Assume interactiveObjectData holds the reference
    }
}
