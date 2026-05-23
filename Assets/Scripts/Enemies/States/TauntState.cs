using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TauntState : State
{
    protected D_TauntState stateData;
    protected bool tauntTimeDone;

    public TauntState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_TauntState stateData) : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
    }

    public override void DoChecks()
    {
        base.DoChecks();
   }
    public override void Enter()
    {
        base.Enter();
        tauntTimeDone = false;
        core.Movement.FacePlayer();
        core.Movement.SetVelocityX(0f);
    }
    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(Time.time >= startTime + stateData.tauntTime)
        {
            tauntTimeDone = true;
        }
        core.Movement.FacePlayer();
        core.Movement.SetVelocityX(0f);
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

}
