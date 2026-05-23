using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class E8_RangedAttackState : RangedAttackState
{
    private Enemy8 enemy;
    private int attackRepeats;

    public E8_RangedAttackState(Entity entity, FiniteStateMachine stateMachine, string animBoolName, Transform attackPosition, D_RangedAttack stateData, Enemy8 enemy) : base(entity, stateMachine, animBoolName, attackPosition, stateData)
    {
        this.enemy = enemy;
        this.attackRepeats = 0; // Initialize the attack repeats count
    }

    public override void Enter()
    {
        base.Enter();
        attackRepeats = 0; // Reset the count when entering the state
    }
    
    public override void Exit()
    {
        base.Exit();
    }
    
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if (isAnimationFinished)
        {
            // Check if it's the first attack and determine if we should repeat 3 times
            if (attackRepeats == 0 && Random.value <= 0.33f) // 1/3 chance to repeat 3 times
            {
                attackRepeats = 3; // Set it to repeat exactly 3 times
            }
            if (attackRepeats > 0)
            {
                isAnimationFinished = false;
                attackRepeats--;
            }
            else
            {
                // If no more repeats, proceed with the next logic
                if (isPlayerInMinAgroRange)
                {
                    stateMachine.ChangeState(enemy.lookForPlayerState);
                }
                else
                {
                    stateMachine.ChangeState(enemy.lookForPlayerState);
                }
            }
        }
    }
    
    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }    
    
    public override void TriggerAttack()
    {
        base.TriggerAttack();
        enemy.UpdateHealth(-1); // Apply self-damage when attacking
    }

    public override void FinishAttack()
    {
        base.FinishAttack();
    }
}
