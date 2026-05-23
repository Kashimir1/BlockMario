using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E8_AmbushState : AmbushState
{
    private Enemy8 enemy;

   public E8_AmbushState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_AmbushState stateData, Enemy8 enemy) : base(entity, stateMachine, animBoolName, stateData)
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
        if(!isGrounded)
        {
            // stateMachine.ChangeState(enemy.returnState);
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


}
