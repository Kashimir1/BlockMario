using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E9_DeadState : DeadState
{
    private Enemy9 enemy;
    private GameObject alive;
    private GameObject top;
    private GameObject bottom;
    private bool dieEnded;
    public E9_DeadState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_DeadState stateData, Enemy9 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
        alive = enemy.transform.Find("Alive").gameObject;
        top = enemy.transform.Find("Broken Top").gameObject;
        bottom = enemy.transform.Find("Broken Bottom").gameObject;
    }
    public override void Enter()
    {
        base.Enter();
        dieEnded = false;
        DieStart();
    }
    public override void Exit()
    {
        base.Exit();
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        entity.Core.Movement.SetVelocityX(0f);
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
        if (!dieEnded)
        {
            entity.Core.GetComponent<BoxCollider2D>().enabled = false;
            entity.Core.Combat.GetComponent<BoxCollider2D>().enabled = false;
            this.enemy.linkedGate = this.enemy.FindGateInScene();          
            if (this.enemy.linkedGate != null)
            {
                this.enemy.linkedGate.FullyOpen(); // Assuming you want to fully open the gate when the miniboss dies
            }
            dieEnded = true;
        }
    }
}
