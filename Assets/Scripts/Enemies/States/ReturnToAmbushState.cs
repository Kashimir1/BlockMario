using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReturnToAmbushState : State
{
    protected D_ReturnToAmbushState stateData;
    protected bool isPlayerInAmbushDetectionRange;
    protected bool isAtAmbushPoint;
    protected Vector2 movementDirection;

    public ReturnToAmbushState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_ReturnToAmbushState stateData) 
        : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();

        isPlayerInAmbushDetectionRange = entity.CheckPlayerInAmbushDetectionRange();
        isAtAmbushPoint = CheckIfAtAmbushPoint();
    }

    public override void Enter()
    {
        base.Enter();
        SetRandomDirectionToAmbush();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
    }

    protected virtual bool CheckIfAtAmbushPoint()
    {
        // Override this method in specific enemy classes to provide specific logic for checking if at ambush point
        return false;
    }

    protected virtual void SetRandomDirectionToAmbush()
    {
        // Override this method in specific enemy classes to set direction towards ambush point
    }
    
}
