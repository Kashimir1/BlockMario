using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    #region State Variables
    public PlayerStateMachine StateMachine { get; private set; }
    public PlayerIdleState IdleState { get; private set; }
    public PlayerMoveState MoveState { get; private set; }
    public PlayerJumpState JumpState { get; private set; }
    public PlayerInAirState InAirState { get; private set; }
    public PlayerLandState LandState { get; private set; }
    public PlayerWallSlideState WallSlideState { get; private set; }

    public PlayerWallGrabState WallGrabState { get; private set; }
    public PlayerWallClimbState WallClimbState { get; private set; }
    public PlayerWallJumpState WallJumpState { get; private set; }
    public PlayerLedgeClimbState LedgeClimbState { get; private set; }    
    public PlayerDashState DashState { get; private set; }
    public PlayerCrouchIdleState CrouchIdleState { get; private set; }
    public PlayerCrouchMoveState CrouchMoveState { get; private set; }
    public PlayerAttackState AttackState { get; private set; }

    [SerializeField]
    private PlayerData playerData;
    [SerializeField]
    private GameObject deathChunkParticle, deathBloodParticle;
    private GameManager GM;
    private float currentHealth;
    private float currentStunResistance;
    private float lastDamageTime;
    private float invuTime;
    protected bool isStunned;
    protected bool isDead;

    private SpriteRenderer spriteRenderer;

    #endregion

    #region Components
    public Core Core { get; private set; }
    public Animator Anim { get; private set; }
    public PlayerInputHandler InputHandler { get; private set; }
    public Rigidbody2D Rb { get; private set; }
    public BoxCollider2D MovementCollider { get; private set; }
    public BoxCollider2D HitboxCollider { get; private set; }

    #endregion

    #region Other Variables

    private List<IDamageable> detectedDamageables = new List<IDamageable>();
    private List<IKnockbackable> detectedKnockbackable = new List<IKnockbackable>();

    public float cleanupInterval = 1f; // Interval in seconds
    private Vector2 velocityWorkspace;

    public bool isKnockbackActive;
    private float knockbackStartTime;
    private int originalFacingDirection;
    private float maxKnockbackTime = 0.4f;

    #endregion
    

    #region Unity Callback Functions
    private void Awake()
    {
            if (playerData == null)
            {
                Debug.LogError("PlayerData is NULL on Player. Assign it in the Inspector on the Player prefab.", this);
                enabled = false;
                return;
            }
        DontDestroyOnLoad(gameObject);
        Core = GetComponentInChildren<Core>();

        StateMachine = new PlayerStateMachine();
        IdleState = new PlayerIdleState(this, StateMachine, playerData, "idle");
        MoveState = new PlayerMoveState(this, StateMachine, playerData, "move");
        JumpState = new PlayerJumpState(this, StateMachine, playerData, "inAir");
        InAirState = new PlayerInAirState(this, StateMachine, playerData, "inAir");
        LandState = new PlayerLandState(this, StateMachine, playerData, "land");
        WallSlideState = new PlayerWallSlideState(this, StateMachine, playerData, "wallSlide");
        WallGrabState = new PlayerWallGrabState(this, StateMachine, playerData, "wallGrab");
        WallClimbState = new PlayerWallClimbState(this, StateMachine, playerData, "wallClimb");
        WallJumpState = new PlayerWallJumpState(this, StateMachine, playerData, "inAir");
        LedgeClimbState = new PlayerLedgeClimbState(this, StateMachine, playerData, "ledgeClimbState");
        DashState = new PlayerDashState(this, StateMachine, playerData, "inAir");
        CrouchIdleState = new PlayerCrouchIdleState(this, StateMachine, playerData, "crouchIdle");
        CrouchMoveState = new PlayerCrouchMoveState(this, StateMachine, playerData, "crouchMove");
        AttackState = new PlayerAttackState(this, StateMachine, playerData, "attack");
        currentHealth = playerData.maxHealth;        
        if (playerData.invuTime != null)
        {
            invuTime = playerData.invuTime;
        }else{
            invuTime = 0.5f;
        }
        GM = GameObject.Find("GameManager").GetComponent<GameManager>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public virtual void Start()
    {
        Anim = GetComponent<Animator>();
        InputHandler = GetComponent<PlayerInputHandler>();
        Rb = GetComponent<Rigidbody2D>();
        MovementCollider = GetComponent<BoxCollider2D>();
        HitboxCollider = Core?.Combat?.GetComponent<BoxCollider2D>();
        StateMachine.Initialize(IdleState);
        StartCoroutine(CleanupDetectedDamageables());
    }
    [SerializeField] private float fallDeathY = -2f;
    public virtual void Update()
    {
        Core?.LogicUpdate();
        StateMachine.CurrentState?.LogicUpdate();
        if(isKnockbackActive)
        {
            CheckKnockback();
        }
        if (!isDead && transform.position.y < fallDeathY)
        {
            Damage(999999f);
        }
    }

    public virtual void FixedUpdate()
    {
        StateMachine.CurrentState?.PhysicsUpdate();
    }

    #endregion

    #region Other Functions

    public void SetColliderHeight(float height)
    {
        Vector2 center = MovementCollider.offset;
        velocityWorkspace.Set(MovementCollider.size.x, height);

        center.y += (height - MovementCollider.size.y) / 2;
        MovementCollider.size = velocityWorkspace;
        MovementCollider.offset = center;
        HitboxCollider.size = velocityWorkspace;
        HitboxCollider.offset = center;
    }

    private void AnimationTrigger() => StateMachine.CurrentState?.AnimationTrigger();
    private void AnimationFinishTrigger() => StateMachine.CurrentState?.AnimationFinishTrigger();
    private void AnimationTurnOnFlipTrigger() => StateMachine.CurrentState?.AnimationTurnOnFlipTrigger();
    private void AnimationTurnOffFlipTrigger() => StateMachine.CurrentState?.AnimationTurnOffFlipTrigger();
    private void AnimationActionTrigger() => StateMachine.CurrentState?.AnimationActionTrigger();

    public void TriggerAttack(float damage)
    {
        // Create a copy of the list to iterate over
        List<IDamageable> damageablesCopy = new List<IDamageable>(detectedDamageables);

        foreach (IDamageable damageable in damageablesCopy)
        {
            // Only apply damage if the detected object is part of a GameObject named "Combat"
            if (damageable is MonoBehaviour mb && mb.gameObject.name == "Combat")
            {
                damageable?.Damage(damage);
            }
        }

        // Clear the original list after the iteration
        EmptyDetected(detectedDamageables);
    }

    public void TriggerKnockback(float knockbackStr, Vector2 knockbackAng, int knockbackDir)
    {
        // Create a copy of the list to iterate over
        List<IKnockbackable> knockbackablesCopy = new List<IKnockbackable>(detectedKnockbackable);

        foreach (IKnockbackable knockbackable in knockbackablesCopy)
        {
            // Check if knockbackable is a MonoBehaviour to access its GameObject
            if (knockbackable is MonoBehaviour mb)
            {
                // Check if the object is null (destroyed)
                if (mb == null || mb.gameObject == null)
                {
                    // Remove the null reference from the list to avoid future errors
                    detectedKnockbackable.Remove(knockbackable);
                    continue;
                }

                // Only apply knockback if the detected object is part of a GameObject named "Combat" or "Platform"
                if (mb.gameObject.name == "Combat" || mb.gameObject.name == "Platforms" || mb.gameObject.name == "SecretDoor")
                {
                    knockbackable?.Knockback(knockbackAng, knockbackStr, knockbackDir);
                }
            } 
        }

        // Clear the original list after the iteration
        EmptyDetected(detectedKnockbackable);
    }


 public void AddToDetected(Collider2D collision)
{
    IDamageable damageable = collision.GetComponentInParent<IDamageable>();
    if (damageable != null)
    {
        detectedDamageables.Add(damageable);
    }

    IKnockbackable knockbackable = collision.GetComponentInParent<IKnockbackable>();
    if (knockbackable != null)
    {
        detectedKnockbackable.Add(knockbackable);
    }
}

    public void RemoveFromDetected(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponentInParent<IDamageable>();

        if (damageable != null)
        {
            detectedDamageables.Remove(damageable);
        }

        IKnockbackable knockbackable = collision.GetComponentInParent<IKnockbackable>();
        if (knockbackable != null)
        {
            detectedKnockbackable.Remove(knockbackable);
        }
    }

   private IEnumerator CleanupDetectedDamageables()
    {
        while (true)
        {
            yield return new WaitForSeconds(cleanupInterval);

            List<IDamageable> toRemove = new List<IDamageable>();

            foreach (var damageable in detectedDamageables)
            {
                if (damageable == null || !damageable.IsAlive())
                {
                    toRemove.Add(damageable);
                }
            }

            foreach (var damageable in toRemove)
            {
                detectedDamageables.Remove(damageable);
            }
        }
    }

    public void EmptyDetected<T>(List<T> detected)
    {
        detected.Clear();
    }

    public virtual void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            return;
        }

        Gizmos.DrawLine(Core.CollisionSenses.LowWallCheck.position, Core.CollisionSenses.LowWallCheck.position + (Vector3)(Vector2.right * Core.Movement.FacingDirection * Core.CollisionSenses.WallCheckDistance));
        Gizmos.DrawLine(Core.CollisionSenses.WallCheck.position, Core.CollisionSenses.WallCheck.position + (Vector3)(Vector2.right * Core.Movement.FacingDirection * Core.CollisionSenses.WallCheckDistance));
        Gizmos.DrawLine(Core.CollisionSenses.LedgeCheckHorizontal.position, Core.CollisionSenses.LedgeCheckHorizontal.position + (Vector3)(Vector2.right * Core.Movement.FacingDirection * Core.CollisionSenses.WallCheckDistance));
        Gizmos.DrawWireSphere(this.LedgeClimbState.cornerPos, 0.5f);
        Gizmos.DrawWireSphere(Core.CollisionSenses.GroundCheck.position, Core.CollisionSenses.GroundCheckRadius);
        Gizmos.DrawWireSphere(Core.CollisionSenses.CeilingCheck.position, Core.CollisionSenses.GroundCheckRadius);
    }

    public void Damage(float amount)
    {
        if (Time.time >= lastDamageTime + invuTime)
        {
            Core.Stats?.DecreaseHealth(amount);

            Instantiate(playerData.hitParticle, this.transform.position, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
            Instantiate(deathBloodParticle, transform.position, deathBloodParticle.transform.rotation);

            if (Core.Stats != null && Core.Stats.currentHealth <= 0)
            {
                isDead = true;
                Die();
            }
            lastDamageTime = Time.time;
            StartCoroutine(Invulnerability());
        }
    }
    public void Knockback(Vector2 angle, float strength, int direction)
    {
        if (Core.Movement == null || isDead) return;

        originalFacingDirection = Core.Movement.FacingDirection;
        Core.Movement.SetVelocity(strength, angle, direction);
        Core.Movement.CanSetVelocity = false;
        isKnockbackActive = true;
        knockbackStartTime = Time.time;

        // You can also apply knockback resistance here if necessary
    }
    private void CheckKnockback()
    {
        if (isKnockbackActive && ((Core.Movement?.CurrentVelocity.y <= 0.01f && Core.Movement.CurrentVelocity.y >= -0.01f) || Time.time >= knockbackStartTime + maxKnockbackTime))
        {
            isKnockbackActive = false;
            if (Core?.Movement != null)
            {
                Core.Movement.CanSetVelocity = true;
                Core.Movement.SetFacingDirection(originalFacingDirection);
            }
        }
    }

    private bool isRespawning;

    private void Die()
    {
        if (isRespawning) return;
        isRespawning = true;

        Instantiate(deathChunkParticle, transform.position, deathChunkParticle.transform.rotation);
        Instantiate(deathBloodParticle, transform.position, deathBloodParticle.transform.rotation);

        StartCoroutine(RespawnAfterDelay(0.15f));
    }

    private IEnumerator RespawnAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        PlayerManager.Instance.RespawnPlayer();
        isRespawning = false;
    }
    public bool IsAlive()
    {
        return !isDead;
    }

    private IEnumerator Invulnerability()
    {
        // Disable the BoxCollider2D
        HitboxCollider.enabled = false;

        // Make the sprite blink
        float elapsedTime = 0f;
        while (elapsedTime < invuTime)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
            elapsedTime += 0.1f;
        }

        // Ensure the sprite is visible at the end
        spriteRenderer.enabled = true;

        // Enable the BoxCollider2D
        HitboxCollider.enabled = true;
    }
    
    public void SetTemporaryInvulnerability(float duration)
    {
        StartCoroutine(TemporaryInvulnerability(duration));
    }

    private IEnumerator TemporaryInvulnerability(float duration)
    {
        if (HitboxCollider != null)
            HitboxCollider.enabled = false;

        yield return new WaitForSeconds(duration);

        if (HitboxCollider != null)
            HitboxCollider.enabled = true;
    }

    public void ResetForRespawn()
    {
        isDead = false;
        isStunned = false;
        isKnockbackActive = false;

        // Reset health (use ONE source of truth — you use Core.Stats in Damage())
        if (Core?.Stats != null)
        {
            Core.Stats.currentHealth = playerData.maxHealth;
        }

        // Stop motion
        if (Rb != null)
        {
            Rb.velocity = Vector2.zero;
            Rb.angularVelocity = 0f;
        }

        // Re-enable colliders & visuals (important because invulnerability disables hitbox)
        if (spriteRenderer != null) spriteRenderer.enabled = true;
        if (MovementCollider != null) MovementCollider.enabled = true;
        if (HitboxCollider != null) HitboxCollider.enabled = true;

        // Reset state machine cleanly
        StateMachine.Initialize(IdleState);
    }


    public Entity GetEntity(IDamageable damageable)
    {
        return null;
    }

    public Player GetPlayer(IDamageable damageable)
    {
        return null;
    }
    public InteractiveObject GetInteractiveObject(IDamageable damageable)
    {
        return null;
    }
    public Core GetCore(IDamageable damageable)
    {
        return null;
    }

    #endregion
}
