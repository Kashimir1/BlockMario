using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IdleState : State
{
    protected D_IdleState stateData;

    protected bool flipAfterIdle;
    protected bool isIdleTimeOver;
    protected bool isTouchingCeiling;
    protected bool isPlayerInMinAgroRange;

    protected float idleTime;

    public IdleState(GameEntityBase entity, FiniteStateMachine stateMachine, string animBoolName, D_IdleState stateData) 
        : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();
        isTouchingCeiling = core.CollisionSenses.Ceiling;
        isPlayerInMinAgroRange = entity.CheckPlayerInMinAgroRange();
        
    }
    
    public override void Enter()
    {
        base.Enter();

        core.Movement.SetVelocityX(0f);
        isIdleTimeOver = false;
        SetRandomIdleTime();
    }
    
    public override void Exit()
    {
        base.Exit();

        if (flipAfterIdle)
        {
            core.Movement.Flip();
        }
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if((idleTime > 0) && (Time.time >= startTime + idleTime))
        {
            isIdleTimeOver = true;
        }
        
        core.Movement.SetVelocityX(0f);

    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    public void SetFlipAfterIdle(bool flip)
    {
        flipAfterIdle = flip;
    }

    private void SetRandomIdleTime()
    {
        idleTime = Random.Range(stateData.minIdleTime, stateData.maxIdleTime);
    }
}
