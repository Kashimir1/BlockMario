using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E5_FlyingChargeState : FlyingChargeState
{
    private Enemy5 enemy;

    public E5_FlyingChargeState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_FlyingChargeState stateData, Enemy5 enemy) 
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

        if (isChargeTimeOver)
        {

            stateMachine.ChangeState(enemy.flyState);

        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
