using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E6_MeleeAttackState : MeleeAttackState
{
    private Enemy6 enemy;

    public E6_MeleeAttackState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, Transform attackPosition, D_MeleeAttack stateData, Enemy6 enemy) : base(entity, stateMachine, animBoolName, attackPosition, stateData)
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

        if(isAnimationFinished)
        {
            if(isPlayerInMinAgroRange)
            {
                stateMachine.ChangeState(enemy.chargeState);
            }
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }    
    
    public override void TriggerAttack()
    {
        base.TriggerAttack();

    }

    public override void FinishAttack()
    {
        base.FinishAttack();
    }
}
