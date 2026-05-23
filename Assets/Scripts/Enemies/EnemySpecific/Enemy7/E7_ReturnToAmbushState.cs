using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E7_ReturnToAmbushState : ReturnToAmbushState
{
    private Enemy7 enemy;

    public E7_ReturnToAmbushState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_ReturnToAmbushState stateData, Enemy7 enemy) 
        : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
        SetRandomDirectionToAmbush();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void LogicUpdate()
    {   
        base.LogicUpdate();

        DoChecks();

        if (isPlayerInAmbushDetectionRange)
        {
            stateMachine.ChangeState(enemy.moveState);
        }
        else if (isAtAmbushPoint)
        {
            stateMachine.ChangeState(enemy.ambushState);
        }
        else
        {
            if (core != null && core.Movement != null)
            {
                core.Movement.SetVelocity(stateData.returnSpeed, movementDirection, 1);
                Debug.Log($"Moving towards ambush point with direction: {movementDirection}");
            }
            else
            {
                Debug.LogError("Core or Core.Movement is null in E7_ReturnToAmbushState");
            }
        }
    }

    protected override bool CheckIfAtAmbushPoint()
    {
        return core != null && core.CollisionSenses != null && core.CollisionSenses.Ground;
    }


}
