using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E1_AmbushState : AmbushState
{
    private Enemy1 enemy;

   public E1_AmbushState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_AmbushState stateData, Enemy1 enemy) : base(entity, stateMachine, animBoolName, stateData)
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
        if(!isTouchingCeiling)
        {
            stateMachine.ChangeState(enemy.idleState);
        }
        else if(isPlayerInAmbushDetectionRange)
        {
            stateMachine.ChangeState(enemy.ambushReleaseState);
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
    public void ActivateAmbush()
    {
        stateMachine.ChangeState(enemy.ambushReleaseState);
    }

}
