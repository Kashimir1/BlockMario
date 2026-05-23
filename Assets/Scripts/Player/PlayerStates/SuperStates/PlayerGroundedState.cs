using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    protected int xInput;
    protected int yInput;
    protected bool isTouchingCeiling;
    
    private bool jumpInput;
    private bool grabInput;
    private bool dashInput;
    private bool interactionInput;
    private bool isGrounded;
    protected bool isTouchingWall;
    protected bool isTouchingLowWall;
    protected bool isTouchingLedge;

    public PlayerGroundedState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName) : base(player, stateMachine, playerData, animBoolName)
    {

    }

    public override void DoChecks()
    {
        base.DoChecks();
        isGrounded = core.CollisionSenses.Ground;
        isTouchingWall = core.CollisionSenses.WallFront;
        isTouchingLowWall = core.CollisionSenses.LowWallFront;
        isTouchingLedge = core.CollisionSenses.LedgeHorizontal;
        isTouchingCeiling = core.CollisionSenses.Ceiling;
        
        if(isTouchingLowWall && !isTouchingLedge)
        {
            player.LedgeClimbState.SetDetectedPosition(player.transform.position);
        }
    }

    public override void Enter()
    {
        base.Enter();

        player.JumpState.ResetAmountOfJumpsLeft();
        player.DashState.ResetCanDash();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        xInput = player.InputHandler.NormInputX;
        yInput = player.InputHandler.NormInputY;
        jumpInput = player.InputHandler.JumpInput;
        grabInput = player.InputHandler.GrabInput;
        dashInput = player.InputHandler.DashInput;
        interactionInput = player.InputHandler.InteractionInput;

        if(player.InputHandler.AttackInput && !isTouchingCeiling)
        {
            stateMachine.ChangeState(player.AttackState);
        }
        else if(jumpInput && player.JumpState.CanJump() && !isTouchingCeiling)
        {
            stateMachine.ChangeState(player.JumpState);
        }
        else if (!isGrounded)
        {
            player.InAirState.StartCoyoteTime();
            stateMachine.ChangeState(player.InAirState);
            if(isTouchingCeiling)
            {
                player.transform.position = new Vector2(player.transform.position.x+(core.Movement.FacingDirection * 0.1f),player.transform.position.y - 1.0f);
            }
        }
        else if (isTouchingWall && grabInput && isTouchingLedge && !isTouchingCeiling)
        {
            stateMachine.ChangeState(player.WallGrabState);
        } 
        else if(dashInput && player.DashState.CheckIfCanDash() && !isTouchingCeiling && playerData.dash)
        {
            stateMachine.ChangeState(player.DashState);
        }   
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }
}
