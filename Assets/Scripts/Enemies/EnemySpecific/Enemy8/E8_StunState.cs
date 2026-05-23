using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E8_StunState : StunState
{
    private Enemy8 enemy;
    private int spawncounter;

    public E8_StunState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, D_StunState stateData, Enemy8 enemy) : base(entity, stateMachine, animBoolName, stateData)
    {
        this.enemy = enemy;
    }
    
    public override void DoChecks()
    {
        base.DoChecks();
    }
    public override void Enter()
    {
        base.Enter();
        spawncounter = 3;
    }
    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if(isStunTimeOver)
            if (spawncounter > 0) {
                spawncounter--;
                isStunTimeOver = false;
                startTime = Time.time;
                this.enemy.SpawnSmallSlimes();        
                GameObject.Instantiate(enemy.deadState.stateData.deathBloodParticle, enemy.aliveGO.transform.position, enemy.deadState.stateData.deathBloodParticle.transform.rotation);
                GameObject.Instantiate(enemy.deadState.stateData.deathChunkParticle, enemy.aliveGO.transform.position, enemy.deadState.stateData.deathChunkParticle.transform.rotation);
       
            } else {        
                this.enemy.linkedGate = this.enemy.FindGateInScene();          
                 if (this.enemy.linkedGate != null)
                {
                    this.enemy.linkedGate.FullyOpen(); // Assuming you want to fully open the gate when the miniboss dies
                }
                this.enemy.SpawnSmallSlimes();
                GameObject.Instantiate(enemy.deadState.stateData.deathBloodParticle, enemy.aliveGO.transform.position, enemy.deadState.stateData.deathBloodParticle.transform.rotation);
                GameObject.Instantiate(enemy.deadState.stateData.deathChunkParticle, enemy.aliveGO.transform.position, enemy.deadState.stateData.deathChunkParticle.transform.rotation);
                stateMachine.ChangeState(enemy.deadState);
            }
        {
           
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
        
    }
}
