using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E11_DeadState : DeadState
{
   private Enemy11 enemy;

    public E11_DeadState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_DeadState stateData, Enemy11 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }
 
    public override void Enter()
    {
        base.Enter();
        
        Debug.Log("DeadState");
        entity.StartCoroutine(DisableAfterDelay());
    }

    private IEnumerator DisableAfterDelay()
    {
        // pick something like your death anim length or a value from stateData
        yield return new WaitForSeconds(0.25f);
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
