using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class GameEntityBase : MonoBehaviour
{
    protected LightingManager lightingManager;
    protected SoundManager soundManager;
    protected MagicManager magicManager;
    public string prefabName { get; protected set; }
    public Core Core { get; protected set; }
    public GameObject aliveGO { get; protected set; }
    public Animator anim { get; protected set; }
    public float currentHealth { get; protected set; }
    public float currentStunResistance { get; protected set; }
    public bool isStunned { get; protected set; }
    public bool isDead { get; protected set; }
    public SpriteRenderer spriteRenderer { get; protected set; }
    public BoxCollider2D HitboxCollider { get; protected set; }
    public int lastDamageDirection { get; protected set; }
    public AnimationToStateMachine atsm { get; protected set; }

    public bool radiusBasedDetection { get; set; } // Moved from Entity

    private GameObject deathChunkInstance;
    

    public virtual void Awake()
    {
        // Base initialization logic
        InitializeDeathChunk();
    }

    public virtual void Start()
    {
        lightingManager = FindObjectOfType<LightingManager>();
        soundManager = FindObjectOfType<SoundManager>();
        magicManager = FindObjectOfType<MagicManager>();
    }

    public virtual void Update() { }

    public virtual void FixedUpdate() { }

    public virtual void Damage(float amount) { }

    public virtual void Knockback(Vector2 angle, float strength, int direction) { }

    public virtual void Die()
    {
        OnDeath();
    }

    protected virtual void OnDeath()
    {
        if (deathChunkInstance != null)
        {
            // Activate and position the death chunk particle system
            deathChunkInstance.transform.position = aliveGO.transform.position;
            deathChunkInstance.SetActive(true);

            // Start particle system and disable after its duration
            ParticleSystem ps = deathChunkInstance.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                ps.Play();
                StartCoroutine(DisableAfterDuration(ps.main.duration));
            }
        }
    }

    private void InitializeDeathChunk()
    {
        GameObject deathChunkPrefab = GetDeathChunkParticle();
        if (deathChunkPrefab != null)
        {
            deathChunkInstance = Instantiate(deathChunkPrefab);
            deathChunkInstance.SetActive(false);  // Initially inactive
        }
    }

    private IEnumerator DisableAfterDuration(float duration)
    {
        yield return new WaitForSeconds(duration);
        deathChunkInstance.SetActive(false); // Deactivate after the particle effect completes
    }

    public virtual bool CheckPlayerInAmbushDetectionRange()
    {
        // Placeholder logic. Override in subclasses if necessary.
        return false;
    }

    public virtual bool CheckPlayerInMinAgroRange()
    {
        // Placeholder logic. Override in subclasses if necessary.
        return false;
    }

    public virtual bool CheckPlayerInMaxAgroRange()
    {
        // Placeholder logic. Override in subclasses if necessary.
        return false;
    }

    public virtual bool CheckPlayerInCloseRangeAction()
    {
        // Placeholder logic. Override in subclasses if necessary.
        return false;
    }

    public virtual bool CheckPlayerInCircularRange(float radius)
    {
        // Placeholder logic. Override in subclasses if necessary.
        return false;
    }

    public virtual void ResetStunResistance()
    {
        // Reset stun resistance logic. Override if needed.
    }
    public virtual void AddToDetected(Collider2D collision)
    {
        // Implement basic logic here or leave it abstract if each subclass has a specific implementation.
    }

    public virtual void RemoveFromDetected(Collider2D collision)
    {
        // Implement basic logic here or leave it abstract if each subclass has a specific implementation.
    }
    public virtual bool IsFacingPlayer()
    {
        if (Core?.Movement == null) return false;

        // Get the player's position
        Vector3 playerPosition = Core.Movement.playerTransform.position;

        // Calculate the direction to the player
        Vector3 directionToPlayer = playerPosition - aliveGO.transform.position;

        // Check if the entity is facing the player based on its facing direction
        if ((directionToPlayer.x > 0 && Core.Movement.FacingDirection > 0) ||
            (directionToPlayer.x < 0 && Core.Movement.FacingDirection < 0))
        {
            return true;
        }

        return false;
    }


    public abstract GameObject GetDeathChunkParticle();

    public abstract void EnemyDetected(Collider2D collision);

    public virtual void OnDrawGizmos() { }
}
