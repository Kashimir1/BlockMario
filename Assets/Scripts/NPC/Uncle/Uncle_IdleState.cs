using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Uncle_IdleState : IdleState
{
    private Uncle npc;

    public Uncle_IdleState(NPC nPC, FiniteStateMachine stateMachine, string animBoolName, D_IdleState stateData, Uncle npc) : base(nPC, stateMachine, animBoolName, stateData)
    {
        this.npc = npc;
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
        if(isIdleTimeOver)
        {
            stateMachine.ChangeState(npc.idleState);
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }


}
