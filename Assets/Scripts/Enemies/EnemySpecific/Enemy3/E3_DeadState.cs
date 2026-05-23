using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E3_DeadState : DeadState
{
    private Enemy3 enemy;
    private GameObject alive;
    private GameObject top;
    private GameObject bottom;

    public E3_DeadState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_DeadState stateData, Enemy3 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
        alive = enemy.transform.Find("Alive").gameObject;
        top = enemy.transform.Find("Broken Top").gameObject;
        bottom = enemy.transform.Find("Broken Bottom").gameObject;
    }

    public override void Enter()
    {
        base.Enter();
        DieStart();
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

    public override void DieStart()
    {
        base.DieStart();
        top.SetActive(true);
        top.transform.position = alive.transform.position;

        // You can add any additional logic for handling the top and bottom parts here
        // For example, setting velocities, applying physics, etc.
    }

    public override void DieEnd()
    {
        base.DieEnd();
        bottom.SetActive(true);
        bottom.transform.position = alive.transform.position;
        alive.SetActive(false);

        // Ensure the main entity is not destroyed here if you want the pieces to remain
    }
}
