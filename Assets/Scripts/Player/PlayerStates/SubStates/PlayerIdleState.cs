using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerIdleState : PlayerGroundedState
{
    public PlayerIdleState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName) : base(player, stateMachine, playerData, animBoolName)
    {
    }

    public override void DoChecks()
    {
        base.DoChecks();
    }

    public override void Enter()
    {
        base.Enter();
        core.Movement.SetVelocityZero();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(!isExitingState)
            core.Movement.SetVelocityX(0f);
            core.Movement.CheckIfShouldFlip(xInput);
            isTouchingLowWall = core.CollisionSenses.LowWallFront;
            isTouchingWall = core.CollisionSenses.WallFront;
            player.LedgeClimbState.SetDetectedPosition(player.transform.position);
            {
            if(xInput != 0 && !isTouchingWall && !isTouchingLowWall)
            {
                stateMachine.ChangeState(player.MoveState);
            }
            else if(yInput == -1)
            {
                stateMachine.ChangeState(player.CrouchIdleState);
            }
            else if (isTouchingLowWall && !isTouchingLedge && xInput == core.Movement.FacingDirection)
            {
                stateMachine.ChangeState(player.LedgeClimbState);
            }
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

}
