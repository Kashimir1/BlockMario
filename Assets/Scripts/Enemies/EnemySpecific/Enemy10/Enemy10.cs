using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy10 : Entity, IStompable
{
    public E10_IdleState idleState { get; private set; }
    public E10_MoveState moveState { get; private set; }
    public E10_PlayerDetectedState playerDetectedState { get; private set; }
    public E10_ChargeState chargeState { get; private set; }
    public E10_LookForPlayerState lookForPlayerState { get; private set; }
    public E10_MeleeAttackState meleeAttackState { get; private set; }
    public E10_RangedAttackState rangedAttackState { get; private set; }
    public E10_StunState stunState { get; private set; }
    public E10_DeadState deadState { get; private set; }
    public E10_AmbushState ambushState { get; private set; }
    public E10_AmbushReleaseState ambushReleaseState { get; private set; }
    public E10_FlattenedState flattenedState { get; private set; }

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
    private D_FlattenedState flattenedStateData;
    
    [SerializeField]
    private Transform meleeAttackPosition;
    [SerializeField]
    private Transform rangedAttackPosition;
    // Add this flag to prevent multiple combinations
    public bool isCombining { get; set; } = false;

    public override void Awake() 
    {
        base.Awake();

        moveState = new E10_MoveState(this, stateMachine, "move", moveStateData, this);
        idleState = new E10_IdleState(this, stateMachine, "idle", idleStateData, this);
        playerDetectedState = new E10_PlayerDetectedState(this, stateMachine, "playerDetected", playerDetectedData, this);
        chargeState = new E10_ChargeState(this, stateMachine, "charge", chargeStateData, this);
        lookForPlayerState = new E10_LookForPlayerState(this, stateMachine, "lookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new E10_MeleeAttackState(this, stateMachine, "meleeAttack", meleeAttackPosition, meleeAttackStateData, this);
        rangedAttackState = new E10_RangedAttackState(this, stateMachine, "rangedAttack", rangedAttackPosition, rangedAttackStateData, this);
        stunState = new E10_StunState(this, stateMachine, "stun", stunStateData, this);
        deadState = new E10_DeadState(this, stateMachine, "dead", deadStateData, this);
        ambushState = new E10_AmbushState(this, stateMachine, "ambush", ambushStateData, this);
        ambushReleaseState = new E10_AmbushReleaseState(this, stateMachine, "ambushRelease", ambushReleaseStateData, this);
        flattenedState = new E10_FlattenedState(this, stateMachine, "flattened", flattenedStateData, this);

        stateMachine.Initialize(idleState);

    }

    public override void Start()
    {
        base.Start();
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
            stateMachine.ChangeState(deadState);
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
        if (Core.Stats.currentHealth <= 0) 
        {
                //Die();
        }
    }

    protected override void OnDeath()
    {
        //base.OnDeath();
        //stateMachine.ChangeState(deadState);
    }
    public void OnStomped()
    {
        stateMachine.ChangeState(flattenedState);
    }
}
