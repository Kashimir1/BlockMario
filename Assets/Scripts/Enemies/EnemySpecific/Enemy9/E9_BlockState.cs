using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E9_BlockState : BlockState
{
    private Enemy9 enemy;

    public E9_BlockState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_BlockState stateData, Enemy9 enemy) : base(entity, stateMachine, animBoolName, stateData)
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

        if(isGrounded)
        {
            core.Movement.SetVelocityX(0f);

            if (isBlockTimeOver)
            {
                if(performCloseRangeAction)
                {
                    stateMachine.ChangeState(enemy.meleeAttackState);
                }
                else if (isPlayerInMinAgroRange)
                {
                    stateMachine.ChangeState(enemy.chargeState);
                }
                else
                {
                    enemy.lookForPlayerState.SetTurnImmediately(true);
                    stateMachine.ChangeState(enemy.lookForPlayerState);
                }
            }
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        
    }
}
