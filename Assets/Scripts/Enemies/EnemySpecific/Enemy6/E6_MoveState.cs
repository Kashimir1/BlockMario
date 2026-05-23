using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6_MoveState : MoveState
{
    private Enemy6 enemy;
    private float directionChangeInterval;
    private float lastDirectionChangeTime;

    public E6_MoveState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_MoveState stateData, Enemy6 enemy) 
        : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }
 
    public override void Enter()
    {
        base.Enter();
        SetRandomDirectionChangeInterval();
        lastDirectionChangeTime = Time.time;
        SetRandomWanderDirection();
    }
    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (Time.time >= lastDirectionChangeTime + directionChangeInterval)
        {
            SetRandomWanderDirection();
            lastDirectionChangeTime = Time.time;
            SetRandomDirectionChangeInterval();
        }
        if(isPlayerInMinAgroRange)
        {
            stateMachine.ChangeState(enemy.chargeState);
        }
        if (!isPlayerInMaxAgroRange && isMoveTimeOver)
        {
            stateMachine.ChangeState(enemy.returnToAmbushState);
        }

        if (core != null && core.Movement != null)
        {
            core.Movement.SetVelocityX(stateData.movementSpeed * core.Movement.FacingDirection);
        }
        else
        {
            Debug.LogError("Core or Core.Movement is null in E6_MoveState");
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    private void SetRandomWanderDirection()
    {
        if (core.Movement.FacingDirection == 1 && isDetectingWall || !isDetectingLedge)
        {
            core.Movement.Flip();
        }
        else if (core.Movement.FacingDirection == -1 && isDetectingWall || !isDetectingLedge)
        {
            core.Movement.Flip();
        }
        else
        {
            // Randomly decide whether to flip direction
            if (Random.value < 0.5f)
            {
                core.Movement.Flip();
            }
        }
    }

    private void SetRandomDirectionChangeInterval()
    {
        float minInterval = moveTime / 4f;
        float maxInterval = moveTime / 2f;
        directionChangeInterval = Random.Range(minInterval, maxInterval);
    }
}
