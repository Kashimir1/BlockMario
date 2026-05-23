using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDetectedState : State
{
    protected D_PlayerDetected stateData;

    protected bool isPlayerInMinAgroRange;
    protected bool isPlayerInMaxAgroRange;
    protected bool performCloseRangeAction;
    protected bool performLongRangeAction;
    protected bool isGrounded;
    protected bool isDetectingLedge;
    protected bool isDetectingWall;

    public PlayerDetectedState(GameEntityBase entity, FiniteStateMachine stateMachine, string animBoolName, D_PlayerDetected stateData) : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();
        isPlayerInMinAgroRange = entity.CheckPlayerInMinAgroRange();
        isPlayerInMaxAgroRange = entity.CheckPlayerInMaxAgroRange();
        isDetectingLedge = core.CollisionSenses.LedgeVertical;
        isDetectingWall = core.CollisionSenses.WallFront;
        performCloseRangeAction = entity.CheckPlayerInCloseRangeAction();
        
        
    }
    public override void Enter()
    {
        base.Enter();
        entity.atsm.playerDetectedState = this;
        performLongRangeAction = false;
        core.Movement.SetVelocityX(0f);
    }
    
    public override void Exit()
    {
        if(entity.radiusBasedDetection) {
        core.Movement.FacePlayer();
        entity.radiusBasedDetection = false;
        }
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if(Time.time >= startTime + stateData.longRangeActionTime)
        {
            performLongRangeAction = true;
        }
        core.Movement.SetVelocityX(0f);
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
    public virtual void EndState()
    {
        performLongRangeAction = true;
         
            Debug.Log("Ending PlayerDetectedState via animation trigger.");
        
    }
}
