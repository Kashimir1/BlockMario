using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy8 : Entity
{
    public E8_IdleState idleState { get; private set; }
    public E8_MoveState moveState { get; private set; }
    public E8_PlayerDetectedState playerDetectedState { get; private set; }
    public E8_ChargeState chargeState { get; private set; }
    public E8_LookForPlayerState lookForPlayerState { get; private set; }
    public E8_MeleeAttackState meleeAttackState { get; private set; }
    public E8_RangedAttackState rangedAttackState { get; private set; }
    public E8_StunState stunState { get; private set; }
    public E8_DeadState deadState { get; private set; }
    public E8_AmbushState ambushState { get; private set; }
    public E8_AmbushReleaseState ambushReleaseState { get; private set; }

    [SerializeField]
    private D_IdleState idleStateData;
    [SerializeField]
    private D_MoveState moveStateData;
    [SerializeField]
    private D_PlayerDetected playerDetectedData;
    [SerializeField]
    private D_ChargeState chargeStateData;
    [SerializeField]
    private D_LookForPlayer lookForPlayerStateData;
    [SerializeField]
    private D_MeleeAttack meleeAttackStateData;
    [SerializeField]
    private D_RangedAttack rangedAttackStateData;
    [SerializeField]
    private D_StunState stunStateData;
    [SerializeField]
    public D_DeadState deadStateData;
    [SerializeField]
    private D_AmbushState ambushStateData;
    [SerializeField]
    private D_AmbushReleaseState ambushReleaseStateData;
    
    [SerializeField]
    private Transform meleeAttackPosition;
    [SerializeField]
    private Transform rangedAttackPosition;
    // Add this flag to prevent multiple combinations
    public bool isCombining { get; set; } = false;
    public Gate linkedGate; 
    

    public override void Awake() 
    {
        base.Awake();

        moveState = new E8_MoveState(this, stateMachine, "move", moveStateData, this);
        idleState = new E8_IdleState(this, stateMachine, "idle", idleStateData, this);
        playerDetectedState = new E8_PlayerDetectedState(this, stateMachine, "playerDetected", playerDetectedData, this);
        chargeState = new E8_ChargeState(this, stateMachine, "charge", chargeStateData, this);
        lookForPlayerState = new E8_LookForPlayerState(this, stateMachine, "lookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new E8_MeleeAttackState(this, stateMachine, "meleeAttack", meleeAttackPosition, meleeAttackStateData, this);
        rangedAttackState = new E8_RangedAttackState(this, stateMachine, "rangedAttack", rangedAttackPosition, rangedAttackStateData, this);
        stunState = new E8_StunState(this, stateMachine, "stun", stunStateData, this);
        deadState = new E8_DeadState(this, stateMachine, "dead", deadStateData, this);
        ambushState = new E8_AmbushState(this, stateMachine, "ambush", ambushStateData, this);
        ambushReleaseState = new E8_AmbushReleaseState(this, stateMachine, "ambushRelease", ambushReleaseStateData, this);
        
        linkedGate = FindGateInScene();
        stateMachine.Initialize(moveState);
    }

    public override void Start()
    {
        linkedGate = FindGateInScene();
        base.Start();
        UpdateSizeBasedOnHealth(); // Ensures health is properly set before updating size
    }

    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();
        Gizmos.DrawWireSphere(meleeAttackPosition.position, meleeAttackStateData.attackRadius);
    }
    
    public override void Damage(float damage)
    {
        base.Damage(damage);
        GameObject.Instantiate(deadState.stateData.deathBloodParticle, aliveGO.transform.position, deadState.stateData.deathBloodParticle.transform.rotation);
    

        if (isDead)
        {
            Destroy(Core.Combat.GetComponent<BoxCollider2D>());
            stateMachine.ChangeState(stunState);
        } else if (!CheckPlayerInMinAgroRange())
        {
            stateMachine.ChangeState(playerDetectedState);
        }
    }
    public void UpdateHealth(float amount)
    {
        Core.Stats.currentHealth = Core.Stats.currentHealth + amount;
        UpdateSizeBasedOnHealth();

    }

    protected override void OnDeath()
    {   
        base.OnDeath();
        stateMachine.ChangeState(stunState);
    }

    public void UpdateSizeBasedOnHealth()
    {
        float health = Core.Stats.currentHealth;
        float maxHealth = Core.Stats.maxHealth;

        float sizeMultiplier = 1;
        aliveGO.transform.localScale = new Vector3(sizeMultiplier, sizeMultiplier, 1f);
    }

    private float GetSizeMultiplier(float currentHealth, float maxHealth)
    {
        if (currentHealth <= 0)
            return 0.6f; // 60% size when health is 0

        float healthPercentage = currentHealth / maxHealth;

        if (healthPercentage <= 1)
        {
            return Mathf.Lerp(0.6f, 1.0f, healthPercentage); // 60% to 100% size for health between 0 and max
        }
        else
        {
            // Increase size for health above max
            return 1.0f + (healthPercentage - 1) * 0.5f; // Scaling up size for health beyond max
        }
    }
    public override void EnemyDetected(Collider2D other)
    {
        base.EnemyDetected(other);

        if (other.GetComponentInParent<Enemy2>() is Enemy2 otherSlime &&
            otherSlime != this && 
            !this.isCombining && 
            !otherSlime.isCombining)
        {
            // Check if the positions are nearly identical
            if (Vector3.Distance(this.transform.position, otherSlime.transform.position) < 0.01f)
            {
                // Positions are too close, so ignore this collision
                return;
            }

            // Proceed with the combination if the slimes are not in the same position
            EnemyManager.Instance.CombineSlimes(this, otherSlime);
        }
    }
    public Gate FindGateInScene()
    {
        // Find the gate by its tag
        GameObject gateObject = GameObject.FindWithTag("Gate");

        if (gateObject != null)
        {
            return gateObject.GetComponent<Gate>();
        }

        Debug.LogWarning("No gate found in the scene!");
        return null;
    }

public void SpawnSmallSlimes()
{
    int slimeCount = 4; // Number of slimes to spawn
    float angleSpread = 90f; // Total angle spread (90 degrees)
    float launchAngle = 90f; // Base launch angle (straight up)
    float distanceFromCenter = 2f; // Distance from the center (attackPosition.position)

    float angleStep = angleSpread / Mathf.Max(slimeCount - 1, 1);
    float startingAngle = -angleSpread / 2;

    for (int i = 0; i < slimeCount; i++)
    {
        float currentAngle = startingAngle + (i * angleStep) + launchAngle;

        // Calculate spawn position based on angle and distance
        float angleRad = currentAngle * Mathf.Deg2Rad;
        Vector2 spawnPosition = new Vector2(
            this.rangedAttackPosition.position.x + Mathf.Cos(angleRad) * distanceFromCenter,
            this.rangedAttackPosition.position.y + Mathf.Sin(angleRad) * distanceFromCenter
        );

        // Spawn the slime at the calculated position and apply knockback
        SpawnSlimeAtPosition(spawnPosition, aliveGO.transform); // Pass the miniboss transform to get its position
    }
}

    private void SpawnSlimeAtPosition(Vector2 spawnPosition, Transform minibossTransform)
    {
        // Load your slime prefab
        GameObject slimePrefab = Resources.Load<GameObject>("slime_2"); // Assume the prefab is named "slime_2_small"
        if (slimePrefab == null)
        {
            Debug.LogError("Failed to load slime prefab");
            return;
        }

        // Instantiate the slime at the calculated spawn position
        GameObject slimeObject = Instantiate(slimePrefab, spawnPosition, Quaternion.identity);
        Enemy2 slime = slimeObject.GetComponent<Enemy2>();
        if (slime != null)
        {
            slime.Core.Initialize(slime.Core);
            slime.Core.Stats.currentHealth = 5f; // Set slime health to 5

            // Calculate the knockback direction: from the miniboss to the slime spawn position
            Vector2 knockbackDirection = (spawnPosition - (Vector2)minibossTransform.position).normalized;

            // Calculate the facing direction based on the relative position
            int facingDirection = (spawnPosition.x - minibossTransform.position.x) > 0 ? 1 : -1;
            // Apply knockback to the slime
            slime.Knockback(knockbackDirection, 30f, 1); // Pass the calculated direction

            // Activate the slime
            slimeObject.SetActive(true);
        }
        else
        {
            Debug.LogError("Failed to find the Enemy2 component on the spawned slime.");
        }
    }





}
