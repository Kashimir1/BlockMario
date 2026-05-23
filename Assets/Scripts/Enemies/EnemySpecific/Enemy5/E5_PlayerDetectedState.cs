using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E5_PlayerDetectedState : PlayerDetectedState
{
    private Enemy5 enemy;
    private Rigidbody2D rb;
    private float originalGravity;

    public E5_PlayerDetectedState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_PlayerDetected stateData, Enemy5 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }
 
    public override void Enter()
    {
        base.Enter();
        rb = entity.transform.Find("Alive").GetComponent<Rigidbody2D>();
        originalGravity = rb.gravityScale;
        rb.gravityScale = -1f;
    }
    
    public override void Exit()
    {
        base.Exit();
        rb.gravityScale = originalGravity;
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();        
        if (performLongRangeAction)
        {
            stateMachine.ChangeState(enemy.flyState);
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
