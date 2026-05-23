using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E11_PlayerDetectedState : PlayerDetectedState
{
    private Enemy11 enemy;

    public E11_PlayerDetectedState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_PlayerDetected stateData, Enemy11 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }
 
    public override void Enter()
    {
        base.Enter();
    }
    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(performLongRangeAction)
        {    

            stateMachine.ChangeState(enemy.moveState);
        }        
        else if(!isPlayerInMaxAgroRange)
        {
            stateMachine.ChangeState(enemy.lookForPlayerState);
        }
        else if(!isDetectingLedge)
        {
            core.Movement.Flip();
            stateMachine.ChangeState(enemy.moveState);
        }
        else if(isDetectingWall)
        {
            core.Movement.Flip();
            stateMachine.ChangeState(enemy.moveState);
        }
        else
        {    

            stateMachine.ChangeState(enemy.moveState);
        } 
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
