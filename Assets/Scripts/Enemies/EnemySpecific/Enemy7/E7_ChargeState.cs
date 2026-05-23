using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E7_ChargeState : ChargeState
{
    private Enemy7 enemy;

    public E7_ChargeState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_ChargeState stateData, Enemy7 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }

    public override void DoChecks()
    {
        base.DoChecks();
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
            
        }
        if (isDetectingWall)
        {
            core.Movement.Flip();
            stateMachine.ChangeState(enemy.moveState);
        }
        else if (isChargeTimeOver)
        {

            if (isPlayerInMaxAgroRange)
            {
                stateMachine.ChangeState(enemy.playerDetectedState);
            }
            else
            {
                stateMachine.ChangeState(enemy.lookForPlayerState);
            }
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
