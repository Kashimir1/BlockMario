using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy9 : Entity
{
    public E9_IdleState idleState { get; private set; }
    public E9_MoveState moveState { get; private set; }
    public E9_PlayerDetectedState playerDetectedState { get; private set; }
    public E9_ChargeState chargeState { get; private set; }
    public E9_LookForPlayerState lookForPlayerState { get; private set; }
    public E9_MeleeAttackState meleeAttackState { get; private set; }
    public E9_RangedAttackState rangedAttackState { get; private set; }
    public E9_StunState stunState { get; private set; }
    public E9_BlockState blockState { get; private set; }
    public E9_DeadState deadState { get; private set; }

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
    private D_BlockState blockStateData;
    [SerializeField]
    private D_DeadState deadStateData;
    
    [SerializeField]
    private Transform meleeAttackPosition;
    [SerializeField]
    private Transform rangedAttackPosition;
    
    [SerializeField]
    public FallingCeiling linkedGate; 

    public override void Awake() 
    {
        base.Awake();

        moveState = new E9_MoveState(this, stateMachine, "move", moveStateData, this);
        idleState = new E9_IdleState(this, stateMachine, "idle", idleStateData, this);
        playerDetectedState = new E9_PlayerDetectedState(this, stateMachine, "playerDetected", playerDetectedData, this);
        chargeState = new E9_ChargeState(this, stateMachine, "charge", chargeStateData, this);
        lookForPlayerState = new E9_LookForPlayerState(this, stateMachine, "lookForPlayer", lookForPlayerStateData, this);
        meleeAttackState = new E9_MeleeAttackState(this, stateMachine, "meleeAttack", meleeAttackPosition, meleeAttackStateData, this);
        rangedAttackState = new E9_RangedAttackState(this, stateMachine, "rangedAttack", rangedAttackPosition, rangedAttackStateData, this);
        stunState = new E9_StunState(this, stateMachine, "stun", stunStateData, this);
        blockState = new E9_BlockState(this, stateMachine, "block", blockStateData, this);
        deadState = new E9_DeadState(this, stateMachine, "dead", deadStateData, this);
        
        linkedGate = FindGateInScene();
    }
    public override void Start() 
    {
        linkedGate = FindGateInScene();
        base.Start();
        stateMachine.Initialize(moveState);
    }


    public override void OnDrawGizmos()
    {
        base.OnDrawGizmos();

        Gizmos.DrawWireSphere(meleeAttackPosition.position, meleeAttackStateData.attackRadius);
    }
    
    
   public override void Damage(float damage)
    {
        if (IsFacingPlayer())
        {
            base.Damage(0f);
            stateMachine.ChangeState(blockState);
        }
        else
        {
            base.Damage(damage);
            GameObject.Instantiate(deadState.stateData.deathBloodParticle, aliveGO.transform.position, deadState.stateData.deathBloodParticle.transform.rotation);
        
            if(isDead)
            {
                stateMachine.ChangeState(deadState);
            }

            else if(isStunned && stateMachine.currentState != stunState)
            {
                lookForPlayerState.SetTurnImmediately(true);
                stateMachine.ChangeState(lookForPlayerState);
            }
        }
    }
    protected override void OnDeath()
    {
        base.OnDeath();
        stateMachine.ChangeState(deadState);
    }


        public override void Knockback(Vector2 angle, float strength, int direction)
    {        
        if (CheckPlayerInCloseRangeAction())
        {
                Debug.LogWarning("Player in closerangeaction");
            base.Knockback(angle,strength,direction);
            // Knock the player back when the platform is hit
            Player player = FindObjectOfType<Player>();
            if (player != null)
            {
                Debug.LogWarning("Player knocked");
                int knockbackDirection = player.Core.Movement.FacingDirection * -1; // Reverse the direction
                player.Knockback(angle, strength/5, knockbackDirection);

                Vector3 collisionPoint = CalculateOffsetPosition(player);
                EmitSound(collisionPoint);
            }
        }
        else
        {
            base.Knockback(angle,strength,direction);
        }
    }
    private Vector3 CalculateOffsetPosition(Player player)
    {
        // Get the WallCheck position
        Vector3 wallCheckPosition = player.Core.CollisionSenses.WallCheck.position;

        // Calculate the offset position by moving 2 units towards the player's facing direction
        Vector3 offset = new Vector3(player.Core.Movement.FacingDirection * 1f, 0f, 0f);

        // Return the new position
        return wallCheckPosition + offset;
    }

    private void EmitSound(Vector3 position)
    {
        // Find the SoundManager in the scene
        SoundManager soundManager = FindObjectOfType<SoundManager>();
        if (soundManager != null)
        {
            soundManager.EmitSound(position, /* distance */ 5.0f);
        }
    }
    public FallingCeiling FindGateInScene()
    {
        // Find the gate by its tag
        GameObject gateObject = GameObject.FindWithTag("Gate");

        if (gateObject != null)
        {
            return gateObject.GetComponent<FallingCeiling>();
        }

        Debug.LogWarning("No gate found in the scene!");
        return null;
    }
}
