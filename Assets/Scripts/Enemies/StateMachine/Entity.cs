using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Entity : GameEntityBase
{
    public FiniteStateMachine stateMachine;
    public D_Entity entityData;

    [SerializeField]
    public new string prefabName;

    [SerializeField]
    private Transform wallCheck;
    [SerializeField]
    private Transform ledgeCheck;
    [SerializeField]
    private Transform playerCheck;
    [SerializeField]
    private Transform groundCheck;
    [SerializeField]
    private Transform ceilingCheck;

    private new float currentStunResistance;
    protected float lastDamageTime;
    private float invuTime = 0.2f;
    private Color originalColor;

    private Vector2 velocityWorkspace;

    protected new bool isStunned;
    protected new bool isDead;

    private new SpriteRenderer spriteRenderer;

    private List<IDamageable> detectedDamageable = new List<IDamageable>();
    private List<IKnockbackable> detectedKnockbackable = new List<IKnockbackable>();

    public bool isKnockbackActive;
    private float knockbackStartTime;
    private int originalFacingDirection;
    private float maxKnockbackTime = 0.4f;
    

    public override void Start()
    {
        base.Start();
    }

    public override void Awake()
    {
        base.Awake();

        aliveGO = transform.Find("Alive").gameObject;
        Core = aliveGO.GetComponentInChildren<Core>();
        Core.Initialize(Core);

        currentHealth = entityData.maxHealth;
        currentStunResistance = entityData.stunResistance;

        anim = aliveGO.GetComponent<Animator>();
        atsm = aliveGO.GetComponent<AnimationToStateMachine>();

        stateMachine = new FiniteStateMachine();
        spriteRenderer = aliveGO.GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        HitboxCollider = Core.GetComponentInChildren<BoxCollider2D>();
    }

    public override void Update()
    {
        base.Update();
        Core.LogicUpdate();
        stateMachine.currentState.LogicUpdate();

        if (isKnockbackActive)
        {
            CheckKnockback();
        }

        if (Time.time >= lastDamageTime + entityData.stunRecoveryTime)
        {
            ResetStunResistance();
        }

    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        stateMachine.currentState.PhysicsUpdate();
    }



    public new void Die()
    {
        OnDeath();
    }

    protected override void OnDeath()
    {
        base.OnDeath();
    }



    public bool IsAlive()
    {
        return !isDead;
    }

    public override void EnemyDetected(Collider2D collision)
    {
    }

    public override GameObject GetDeathChunkParticle()
    {
        return entityData?.deathChunkParticle; // Assume entityData holds the reference
    }

    public override void AddToDetected(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponentInParent<IDamageable>();

        if (damageable != null && damageable.IsPlayer())
        {
            detectedDamageable.Add(damageable);
            if (entityData.touchDamage != 0)
                damageable.Damage(entityData.touchDamage);
        }
        IKnockbackable knockbackable = collision.GetComponentInParent<IKnockbackable>();

        if (knockbackable != null && knockbackable.IsPlayer())
        {
            detectedKnockbackable.Add(knockbackable);
            if (entityData.touchKnockbackStr != 0)
                knockbackable.Knockback(entityData.touchKnockbackAng, entityData.touchKnockbackStr, knockbackable.GetCore(knockbackable).Movement.FacingDirection * -1);
        }
    }

    public override void RemoveFromDetected(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {
            detectedDamageable.Remove(damageable);
        }

        IKnockbackable knockbackable = collision.GetComponentInParent<IKnockbackable>();

        if (knockbackable != null)
        {
            detectedKnockbackable.Remove(knockbackable);
        }
    }

    public void TriggerAttack(float damage)
    {
        foreach (IDamageable item in detectedDamageable)
        {
            item.Damage(damage);
        }
    }

    protected IEnumerator EnemyInvu()
    {
        HitboxCollider.enabled = false;

        float elapsedTime = 0f;
        bool flashRed = true;
        while (elapsedTime < invuTime)
        {
            spriteRenderer.color = flashRed ? Color.red : originalColor;
            flashRed = !flashRed;
            yield return new WaitForSeconds(0.1f);
            elapsedTime += 0.1f;
        }

        spriteRenderer.color = originalColor;
        HitboxCollider.enabled = true;
    }

      public override bool CheckPlayerInAmbushDetectionRange()
    {
        RaycastHit2D hit = Physics2D.Raycast(playerCheck.position, aliveGO.transform.right, entityData.ambushDetectionDistance, entityData.whatIsPlayer);
        Collider2D circleHit = Physics2D.OverlapCircle(playerCheck.position, entityData.ambushDetectionRadius, entityData.whatIsPlayer);
        if (hit.collider != null)
        {
            radiusBasedDetection = false;
            return true;
        }
        else if (circleHit != null)
        {
            radiusBasedDetection = true;
            return true;
        }
        else
        {
            return false;
        }
    }

    public override bool CheckPlayerInMinAgroRange()
    {
        RaycastHit2D hit = Physics2D.Raycast(playerCheck.position, aliveGO.transform.right, entityData.minAgroDistance, entityData.whatIsPlayer);
        Collider2D circleHit = Physics2D.OverlapCircle(playerCheck.position, entityData.minAgroRadius, entityData.whatIsPlayer);
        if (hit.collider != null)
        {
            radiusBasedDetection = false;
            return true;
        }
        else if (circleHit != null)
        {
            radiusBasedDetection = true;
            return true;
        }
        else
        {
            return false;
        }
    }

    public override bool CheckPlayerInMaxAgroRange()
    {
        RaycastHit2D hit = Physics2D.Raycast(playerCheck.position, aliveGO.transform.right, entityData.maxAgroDistance, entityData.whatIsPlayer);
        Collider2D circleHit = Physics2D.OverlapCircle(playerCheck.position, entityData.maxAgroRadius, entityData.whatIsPlayer);
        if (hit.collider != null)
        {
            radiusBasedDetection = false;
            return true;
        }
        else if (circleHit != null)
        {
            radiusBasedDetection = true;
            return true;
        }
        else
        {
            return false;
        }
    }

    public override bool CheckPlayerInCloseRangeAction()
    {
        return Physics2D.Raycast(playerCheck.position, aliveGO.transform.right, entityData.closeRangeActionDistance, entityData.whatIsPlayer);
    }

    public override bool CheckPlayerInCircularRange(float radius)
    {
        Collider2D hit = Physics2D.OverlapCircle(transform.position, radius, entityData.whatIsPlayer);
        return hit != null;
    }

    public override void Damage(float amount)
    {
        if (isDead) return;  // Ignore damage if already dead

        Core.Stats.DecreaseHealth(amount);  // Reduce health
        DamageHop(entityData.damageHopSpeed);  // Apply damage hop effect

        Instantiate(entityData.hitParticle, aliveGO.transform.position, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));  // Show hit particles

        if (Core.Stats.currentHealth <= 0)
        {
            isDead = true;  // Mark as dead
            Die();  // Trigger death logic
        }
        else
        {
            lastDamageTime = Time.time;
            StartCoroutine(EnemyInvu());  // Apply invulnerability period after taking damage
        }
    }
    public override void Knockback(Vector2 angle, float strength, int direction)
    {
        if (isDead || Core.Movement == null) return;  // No knockback if dead or if movement component is missing

        float adjustedStrength = strength * (1 - entityData.knockbackResistance);  // Adjust knockback strength based on resistance
        originalFacingDirection = Core.Movement.FacingDirection;
        Core.Movement.SetVelocity(adjustedStrength, angle, direction);  // Apply knockback velocity
        Core.Movement.CanSetVelocity = false;  // Temporarily disable movement control
        isKnockbackActive = true;
        knockbackStartTime = Time.time;
    }
    private void CheckKnockback()
    {
        if (isKnockbackActive && ((Core.Movement?.CurrentVelocity.y <= 0.01f && Core.Movement.CurrentVelocity.y >= -0.01f) || Time.time >= knockbackStartTime + maxKnockbackTime))
        {
            isKnockbackActive = false;  // End knockback
            if (Core?.Movement != null)
            {
                Core.Movement.CanSetVelocity = true;  // Restore movement control
                Core.Movement.FacePlayer();  // Optionally face player after knockback
            }
        }
    }
    public virtual void DamageHop(float velocity)
    {
        velocityWorkspace.Set(Core.Movement.Rb.velocity.x, velocity);
        Core.Movement.Rb.velocity = velocityWorkspace;  // Apply the hop effect
    }




}
