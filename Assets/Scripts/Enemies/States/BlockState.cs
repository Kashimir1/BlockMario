using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockState : State
{
    protected D_BlockState stateData;

    protected bool isBlockTimeOver;
    protected bool isGrounded;
    protected bool isMovementStopped;
    protected bool performCloseRangeAction;
    protected bool isPlayerInMinAgroRange;

    public BlockState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_BlockState stateData) : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();
        isGrounded = core.CollisionSenses.Ground;
        performCloseRangeAction = entity.CheckPlayerInCloseRangeAction();
        isPlayerInMinAgroRange = entity.CheckPlayerInMinAgroRange();
    }
    public override void Enter()
    {
        base.Enter();

        isMovementStopped = false;
        isBlockTimeOver = false;
    }
    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();        
        if(Time.time > startTime + stateData.blockTime)
        {
            isBlockTimeOver = true;
        }

    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        
    }
}
