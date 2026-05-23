using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Uncle_MoveState : MoveState
{
    private Uncle npc;

    public Uncle_MoveState(NPC nPC, FiniteStateMachine stateMachine, string animBoolName, D_MoveState stateData, Uncle npc) : base(nPC, stateMachine, animBoolName, stateData)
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
        if(isPlayerInMinAgroRange)
        {
            stateMachine.ChangeState(npc.playerDetectedState);
        }
        else if(isDetectingWall || !isDetectingLedge) 
        {
            npc.idleState.SetFlipAfterIdle(true);
            stateMachine.ChangeState(npc.idleState);
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

}
