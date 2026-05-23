using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAttackState : PlayerAbilityState
{
   
    private bool attackInput;
    protected int attackCounter;
    private bool isAttacking;
    private bool movement;
    private float attackMovementVelocity;
    public PlayerAttackState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName) : base(player, stateMachine, playerData, animBoolName)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();

        isAbilityDone = true;

    }

    public override void AnimationTrigger()
    {
        base.AnimationTrigger();
        isAttacking = !isAttacking;
        movement = false;
    }

    public override void DoChecks()
    {
        base.DoChecks();
    }

    public override void Enter()
    {
        base.Enter();
        attackMovementVelocity = playerData.attackMovementVelocity;
        attackCounter = 0;
        player.Anim.SetInteger("attackCounter", attackCounter);
        isAttacking = true;
        movement = true;
        canFlip = true;
        player.InputHandler.UseAttackInput();

    }
    public override void Exit()
    {
        base.Exit();
        attackCounter = 0;
    }
    public override void LogicUpdate()
    {
        base.LogicUpdate();
        xInput = player.InputHandler.NormInputX;
        attackInput = player.InputHandler.AttackInput;
        if(canFlip)
        {
            core.Movement.CheckIfShouldFlip(xInput);
        }
        if(!isExitingState)
        {
            if(movement)
            {
                core.Movement.SetVelocityX(attackMovementVelocity * core.Movement.FacingDirection);
            }
            else
            {
                core.Movement.SetVelocityZero();
            }
            if(attackInput && !isAttacking)
            {
                attackCounter++;
                player.Anim.SetInteger("attackCounter", attackCounter);
                isAttacking = true;
                player.InputHandler.UseAttackInput();
            }
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }    
    public override void AnimationActionTrigger()
    {
        player.TriggerKnockback(playerData.attackKnockbackStr,playerData.attackKnockbackAng,core.Movement.FacingDirection);
        player.TriggerAttack(playerData.attackDamage);
    }
    
}
