using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlyingChargeState : State
{
    protected D_FlyingChargeState stateData;
    protected bool isPlayerInMinAgroRange;
    protected bool isPlayerInMaxAgroRange;
    protected bool isChargeTimeOver;
    protected float chargeTime;
    protected Vector2 directionToPlayer;
    private Rigidbody2D rb;
    private float originalGravity;

    public FlyingChargeState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_FlyingChargeState stateData) 
        : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();

        isPlayerInMinAgroRange = entity.CheckPlayerInMinAgroRange();
        isPlayerInMaxAgroRange = entity.CheckPlayerInMaxAgroRange();
        // Add additional checks if needed
    }

    public override void Enter()
    {
        base.Enter();
        isChargeTimeOver = false;
        rb = entity.aliveGO.GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;
        rb.gravityScale = 0f; // Disable gravity for smooth flying

        // Calculate direction to the player
        Vector3 playerPosition = GameObject.FindWithTag("Player").transform.position;
        directionToPlayer = (playerPosition - entity.aliveGO.transform.position).normalized;


        SetRandomChargeTime();
        core.Movement.SetVelocity(stateData.chargeSpeed, directionToPlayer, 1);

        // Check if we need to flip the entity
        if (directionToPlayer.x < 0 && core.Movement.FacingDirection > 0)
        {
            core.Movement.Flip();
        }
        else if (directionToPlayer.x > 0 && core.Movement.FacingDirection < 0)
        {
            core.Movement.Flip();
        }
    }

    public override void Exit()
    {
        base.Exit();
        rb.gravityScale = originalGravity;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (Time.time >= startTime + chargeTime)
        {
            isChargeTimeOver = true;
        }

        // Continue moving towards the player
        core.Movement.SetVelocity(stateData.chargeSpeed, directionToPlayer, 1);
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    private void SetRandomChargeTime()
    {
        chargeTime = Random.Range(stateData.minChargeTime, stateData.maxChargeTime);
    }
}
