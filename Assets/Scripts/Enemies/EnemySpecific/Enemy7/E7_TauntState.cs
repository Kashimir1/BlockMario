using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E7_TauntState : TauntState
{
    private Enemy7 enemy;

    public E7_TauntState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_TauntState stateData, Enemy7 enemy) 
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
        if (tauntTimeDone)
        {
            stateMachine.ChangeState(enemy.idleState);
        }
    }
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }


}
