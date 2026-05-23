using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E10_AmbushReleaseState : AmbushReleaseState
{
    private Enemy10 enemy;

   public E10_AmbushReleaseState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_AmbushReleaseState stateData, Enemy10 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }

    public override void Enter()
    {
        base.Enter();
        
        Debug.Log("AmbushReleaseState");
    }
    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (animationOver)
        {
            stateMachine.ChangeState(enemy.idleState);
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
    public override void EndState()
    {
        base.EndState();
    }
    public override void ReturnGravity()
    {
        base.ReturnGravity();
    }

}
