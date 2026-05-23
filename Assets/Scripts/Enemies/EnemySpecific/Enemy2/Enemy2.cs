using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy2 : Entity, ISoundReactable
{
    public E2_IdleState idleState { get; private set; }
    public E2_MoveState moveState { get; private set; }
    public E2_PlayerDetectedState playerDetectedState { get; private set; }
    public E2_ChargeState chargeState { get; private set; }
    public E2_LookForPlayerState lookForPlayerState { get; private set; }
    public E2_MeleeAttackState meleeAttackState { get; private set; }
    public E2_RangedAttackState rangedAttackState { get; private set; }
    public E2_StunState stunState { get; private set; }
    public E2_DeadState deadState { get; private set; }
    public E2_AmbushState ambushState { get; private set; }
    public E2_AmbushReleaseState ambushReleaseState { get; private set; }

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

    public override void Awake() 
    {
        base.Awake();

        moveState = new E2_MoveState(this, stateMachine, "move", moveStateData, this);
        idleState = new E2_IdleState(this, stateMachine, "idle", idleStateData, this);
        playerDetectedState = new E2_PlayerDetectedState(this, stateMachine, "playerDetected", playerDetectedData, this);
        chargeState = new E2_ChargeState(this, stateMachine, "charge", chargeStateData, this);
        lookForPlayerState = new E2_LookForPlayerState(this, stateMachine, "lookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new E2_MeleeAttackState(this, stateMachine, "meleeAttack", meleeAttackPosition, meleeAttackStateData, this);
        rangedAttackState = new E2_RangedAttackState(this, stateMachine, "rangedAttack", rangedAttackPosition, rangedAttackStateData, this);
        stunState = new E2_StunState(this, stateMachine, "stun", stunStateData, this);
        deadState = new E2_DeadState(this, stateMachine, "dead", deadStateData, this);
        ambushState = new E2_AmbushState(this, stateMachine, "ambush", ambushStateData, this);
        ambushReleaseState = new E2_AmbushReleaseState(this, stateMachine, "ambushRelease", ambushReleaseStateData, this);
        if(Core.CollisionSenses.CeilingCheck){
            stateMachine.Initialize(ambushState);
        }
        else {
            stateMachine.Initialize(idleState);
        }
    }

    public override void Start()
    {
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
        UpdateSizeBasedOnHealth(); // Update size whenever damage is taken

        if (isDead)
        {
            stateMachine.ChangeState(deadState);
        }
        else if (isStunned && stateMachine.currentState != stunState)
        {
            stateMachine.ChangeState(stunState);
        }
        
        else if (!CheckPlayerInMinAgroRange())
        {
            lookForPlayerState.SetTurnImmediately(true);
            stateMachine.ChangeState(lookForPlayerState);
        }
    }
    public void UpdateHealth(float amount)
    {
        Core.Stats.currentHealth = Core.Stats.currentHealth + amount;
        UpdateSizeBasedOnHealth();
        if (Core.Stats.currentHealth <= 0) 
        {
                Die();
        }
    }

    protected override void OnDeath()
    {
        base.OnDeath();
        stateMachine.ChangeState(deadState);
    }

    public void UpdateSizeBasedOnHealth()
    {
        float health = Core.Stats.currentHealth;
        float maxHealth = Core.Stats.maxHealth;

        float sizeMultiplier = GetSizeMultiplier(health, maxHealth);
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

    public void ReactToSound(Vector3 soundPosition, float intensity)
    {
        if (stateMachine.currentState == ambushState)
        {
            ambushState.ActivateAmbush();
        }
    }

}
