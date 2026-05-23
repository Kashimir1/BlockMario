using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E5_FlyState : FlyState
{
    private Enemy5 enemy;

    public E5_FlyState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_FlyState stateData, Enemy5 enemy) 
        : base(entity, stateMachine, animBoolName, stateData)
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

        if (isFlyTimeOver && !isPlayerInAmbushDetectionRange)
        {
            stateMachine.ChangeState(enemy.returnToAmbushState);
        }

        if (isPlayerInMaxAgroRange)
        {
            stateMachine.ChangeState(enemy.flyingChargeState);
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
