using UnityEngine;

public class State
{
    protected FiniteStateMachine stateMachine;
    protected GameEntityBase entity; // Generalizing to GameEntityBase
    protected Core core;

    protected float startTime;
    protected string animBoolName;

    public State(GameEntityBase entity, FiniteStateMachine stateMachine, string animBoolName)
    {
        this.entity = entity;
        this.stateMachine = stateMachine;
        this.animBoolName = animBoolName;
        core = entity.Core;

    }

    public virtual void Enter()
    {
        startTime = Time.time;
        entity.anim.SetBool(animBoolName, true);
        DoChecks();
    }

    public virtual void Exit()
    {
        entity.anim.SetBool(animBoolName, false);
    }

    public virtual void LogicUpdate()
    {
        // Log if necessary to see if this is being called
    }

    public virtual void PhysicsUpdate()
    {
        DoChecks();
    }

    public virtual void DoChecks()
    {
        // Log specific checks if necessary
    }
}
