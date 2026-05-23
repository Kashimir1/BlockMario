using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveState : State
{
    protected D_MoveState stateData;

    protected bool isDetectingWall;
    protected bool isDetectingLedge;
    protected bool isPlayerInMinAgroRange;
    protected bool isPlayerInMaxAgroRange;
    protected bool isGrounded;
    protected bool isTouchingCeiling;
    protected bool isLitistetty;
    protected bool isMoveTimeOver;
    protected float moveTime;

    public MoveState(GameEntityBase entity, FiniteStateMachine stateMachine, string animBoolName, D_MoveState stateData) : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();
        
        isDetectingLedge = core.CollisionSenses.LedgeVertical;
        isDetectingWall = core.CollisionSenses.WallFront;
        isGrounded = core.CollisionSenses.Ground;
        isTouchingCeiling = core.CollisionSenses.Ceiling;
        isPlayerInMinAgroRange = entity.CheckPlayerInMinAgroRange();
        isPlayerInMaxAgroRange = entity.CheckPlayerInMaxAgroRange();
    }
public override void Enter()
{
    base.Enter();

    // Ensure Movement is being accessed and velocity is set correctly
    if (core.Movement != null)
    {
        core.Movement.SetVelocityX(stateData.movementSpeed * core.Movement.FacingDirection);
    }
    else
    {
        Debug.LogWarning($"{entity.name}: Movement component is missing!");
    }

    isMoveTimeOver = false;
    SetRandomMoveTime();
}

    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if((moveTime > 0) && (Time.time >= startTime + moveTime))
        {
            isMoveTimeOver = true;
        }
        if (isGrounded)
        {
        core.Movement.SetVelocityX(stateData.movementSpeed * core.Movement.FacingDirection);
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        
    }
    private void SetRandomMoveTime()
    {
        moveTime = Random.Range(stateData.minMoveTime, stateData.maxMoveTime);
    }
}
