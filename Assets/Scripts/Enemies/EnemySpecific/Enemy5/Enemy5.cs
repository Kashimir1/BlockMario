using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy5 : Entity
{
    public E5_IdleState idleState { get; private set; }
    public E5_FlyState flyState { get; private set; }
    public E5_FlyingChargeState flyingChargeState { get; private set; }
    public E5_PlayerDetectedState playerDetectedState { get; private set; }
    public E5_ChargeState chargeState { get; private set; }
    public E5_LookForPlayerState lookForPlayerState { get; private set; }
    public E5_MeleeAttackState meleeAttackState { get; private set; }
    public E5_StunState stunState { get; private set; }
    public E5_DeadState deadState { get; private set; }
    public E5_AmbushState ambushState { get; private set; }
    public E5_ReturnToAmbushState returnToAmbushState { get; private set; }

    [SerializeField]
    private D_IdleState idleStateData;
    [SerializeField]
    private D_FlyState flyStateData;
    [SerializeField]
    private D_FlyingChargeState flyingChargeStateData;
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
    private D_DeadState deadStateData;
    [SerializeField]
    private D_AmbushState ambushStateData;
    [SerializeField]
    private D_ReturnToAmbushState returnToAmbushStateData;
    
    [SerializeField]
    private Transform meleeAttackPosition;
    

    public override void Awake() 
    {
        base.Awake();

        flyState = new E5_FlyState(this, stateMachine, "fly", flyStateData, this);
        flyingChargeState = new E5_FlyingChargeState(this, stateMachine, "flyingCharge", flyingChargeStateData, this);
        idleState = new E5_IdleState(this, stateMachine, "idle", idleStateData, this);
        playerDetectedState = new E5_PlayerDetectedState(this, stateMachine, "playerDetected", playerDetectedData, this);
        chargeState = new E5_ChargeState(this, stateMachine, "charge", chargeStateData, this);
        lookForPlayerState = new E5_LookForPlayerState(this, stateMachine, "lookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new E5_MeleeAttackState(this, stateMachine, "meleeAttack", meleeAttackPosition, meleeAttackStateData, this);
        stunState = new E5_StunState(this, stateMachine, "stun", stunStateData, this);
        deadState = new E5_DeadState(this, stateMachine, "dead", deadStateData, this);
        ambushState = new E5_AmbushState(this, stateMachine, "ambush", ambushStateData, this);
        returnToAmbushState = new E5_ReturnToAmbushState(this, stateMachine, "returnToAmbush", returnToAmbushStateData, this);
        
        stateMachine.Initialize(ambushState);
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
       
        if(isDead)
        {
            stateMachine.ChangeState(deadState);
        }

        else if(isStunned && stateMachine.currentState != stunState)
        {
            stateMachine.ChangeState(stunState);
        }
    }
    protected override void OnDeath()
    {
        base.OnDeath();
        stateMachine.ChangeState(deadState);
    }
}
