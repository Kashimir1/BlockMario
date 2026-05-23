using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E8_PlayerDetectedState : PlayerDetectedState
{
    private Enemy8 enemy;

    public E8_PlayerDetectedState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_PlayerDetected stateData, Enemy8 enemy) : base(entity, stateMachine, animBoolName, stateData)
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
        if(performCloseRangeAction)
        {
            stateMachine.ChangeState(enemy.meleeAttackState);
        }
        else if(performLongRangeAction && (core.Stats.currentHealth > 1))
        {            
            int randomChoice = Random.Range(0, 2);

            if (randomChoice == 0)
            {
                stateMachine.ChangeState(enemy.rangedAttackState);
            }
            else
            {
                stateMachine.ChangeState(enemy.chargeState);
            }
        }        
        else if(performLongRangeAction)
        {
            stateMachine.ChangeState(enemy.chargeState);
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
