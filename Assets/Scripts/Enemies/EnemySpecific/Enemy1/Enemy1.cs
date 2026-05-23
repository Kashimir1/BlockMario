using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy1 : Entity, ISoundReactable
{
    public E1_IdleState idleState { get; private set; }
    public E1_MoveState moveState { get; private set; }
    public E1_PlayerDetectedState playerDetectedState { get; private set; }
    public E1_ChargeState chargeState { get; private set; }
    public E1_LookForPlayerState lookForPlayerState { get; private set; }
    public E1_MeleeAttackState meleeAttackState { get; private set; }
    public E1_StunState stunState { get; private set; }
    public E1_DeadState deadState { get; private set; }
    public E1_AmbushState ambushState { get; private set; }
    public E1_AmbushReleaseState ambushReleaseState { get; private set; }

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
    private D_StunState stunStateData;
    [SerializeField]
    public D_DeadState deadStateData;
    [SerializeField]
    private D_AmbushState ambushStateData;
    [SerializeField]
    private D_AmbushReleaseState ambushReleaseStateData;

    [SerializeField]
    private Transform meleeAttackPosition;
    // Add this flag to prevent multiple combinations
    public bool isCombining { get; set; } = false;
    public override void Awake()
    {
        base.Awake();

        moveState = new E1_MoveState(this, stateMachine, "move", moveStateData, this);
        idleState = new E1_IdleState(this, stateMachine, "idle", idleStateData, this);
        playerDetectedState = new E1_PlayerDetectedState(this, stateMachine, "playerDetected", playerDetectedData, this);
        chargeState = new E1_ChargeState(this, stateMachine, "charge", chargeStateData, this);
        lookForPlayerState = new E1_LookForPlayerState(this, stateMachine, "lookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new E1_MeleeAttackState(this, stateMachine, "meleeAttack", meleeAttackPosition, meleeAttackStateData, this);
        stunState = new E1_StunState(this, stateMachine, "stun", stunStateData, this);
        deadState = new E1_DeadState(this, stateMachine, "dead", deadStateData, this);
        ambushState = new E1_AmbushState(this, stateMachine, "ambush", ambushStateData, this);
        ambushReleaseState = new E1_AmbushReleaseState(this, stateMachine, "ambushRelease", ambushReleaseStateData, this);
        
        stateMachine.Initialize(ambushState);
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

        UpdateSizeBasedOnHealth();

        if (isDead)
        {
            stateMachine.ChangeState(deadState);
        }
        else if (isStunned && stateMachine.currentState != stunState)
        {
            stateMachine.ChangeState(stunState);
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

    if (other.GetComponentInParent<Enemy1>() is Enemy1 otherSlime &&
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
