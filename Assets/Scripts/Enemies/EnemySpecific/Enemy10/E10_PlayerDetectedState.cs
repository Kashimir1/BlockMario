using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E10_PlayerDetectedState : PlayerDetectedState
{
    private Enemy10 enemy;

    public E10_PlayerDetectedState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_PlayerDetected stateData, Enemy10 enemy) : base(entity, stateMachine, animBoolName, stateData)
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

            stateMachine.ChangeState(enemy.rangedAttackState);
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
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
