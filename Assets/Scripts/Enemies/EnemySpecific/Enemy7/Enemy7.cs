using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy7 : Entity
{
    public E7_MoveState moveState { get; private set; }
    public E7_IdleState idleState { get; private set; }
    public E7_PlayerDetectedState playerDetectedState { get; private set; }
    public E7_ChargeState chargeState { get; private set; }
    public E7_LookForPlayerState lookForPlayerState { get; private set; }
    public E7_MeleeAttackState meleeAttackState { get; private set; }
    public E7_StunState stunState { get; private set; }
    public E7_DeadState deadState { get; private set; }
    public E7_AmbushState ambushState { get; private set; }
    public E7_ReturnToAmbushState returnToAmbushState { get; private set; }
    public E7_TauntState tauntState { get; private set; }

    [SerializeField]
    private D_MoveState moveStateData;
    [SerializeField]
    private D_IdleState idleStateData;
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
    private D_TauntState tauntStateData;
    
    [SerializeField]
    private Transform meleeAttackPosition;
    [SerializeField]
    public GameObject ratPrefab;
    [SerializeField]
    public Transform ratSpawnPoint;
    

    public override void Awake() 
    {
        base.Awake();
        moveState = new E7_MoveState(this, stateMachine, "move", moveStateData, this);
        idleState = new E7_IdleState(this, stateMachine, "idle", idleStateData, this);
        playerDetectedState = new E7_PlayerDetectedState(this, stateMachine, "playerDetected", playerDetectedData, this);
        chargeState = new E7_ChargeState(this, stateMachine, "charge", chargeStateData, this);
        lookForPlayerState = new E7_LookForPlayerState(this, stateMachine, "lookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new E7_MeleeAttackState(this, stateMachine, "meleeAttack", meleeAttackPosition, meleeAttackStateData, this);
        stunState = new E7_StunState(this, stateMachine, "stun", stunStateData, this);
        deadState = new E7_DeadState(this, stateMachine, "dead", deadStateData, this);
        ambushState = new E7_AmbushState(this, stateMachine, "ambush", ambushStateData, this);
        returnToAmbushState = new E7_ReturnToAmbushState(this, stateMachine, "returnToAmbush", returnToAmbushStateData, this);
        tauntState = new E7_TauntState(this, stateMachine, "taunt", tauntStateData, this);
        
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
