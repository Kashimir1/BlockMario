using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E8_DeadState : DeadState
{
   private Enemy8 enemy;

    public E8_DeadState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_DeadState stateData, Enemy8 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }
 
    public override void Enter()
    {
        base.Enter();
        
        entity.gameObject.SetActive(false);
        
    }
    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
