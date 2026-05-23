using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E5_AmbushState : AmbushState
{
    private Enemy5 enemy;

   public E5_AmbushState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_AmbushState stateData, Enemy5 enemy) : base(entity, stateMachine, animBoolName, stateData)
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
            stateMachine.ChangeState(enemy.playerDetectedState);
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }


}
