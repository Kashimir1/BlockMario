using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerLedgeClimbState : PlayerState
{
    private Vector2 detectedPos;
    public Vector2 cornerPos;
    private Vector2 startPos;
    private Vector2 stopPos;
    private Vector2 workspace;
    private bool isHanging;
    private bool isClimbing;
    private bool jumpInput;
    private bool isTouchingCeiling;
    private bool lowLedge;

    private int xInput;
    private int yInput;

    public PlayerLedgeClimbState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName) : base(player, stateMachine, playerData, animBoolName)
    {
    }

    public override void AnimationFinishTrigger()
    {
        base.AnimationFinishTrigger();
        player.Anim.SetBool("climbLedge", false);
        player.Anim.SetBool("lowLedge", false);
    }

    public override void AnimationTrigger()
    {
        base.AnimationTrigger();

        isHanging = true;
    }

    public override void DoChecks()
    {
        base.DoChecks();
    }

    public override void Enter()
    {
        base.Enter();
        CheckForSpace();
        if(core.CollisionSenses.LowWallFront && !core.CollisionSenses.WallFront)
        {   
            lowLedge = true;
            player.Anim.SetBool("lowLedge", true);
        }

        core.Movement.SetVelocityZero();
        player.transform.position = detectedPos;
        cornerPos = DetermineCornerPosition(lowLedge);
        
        startPos.Set(cornerPos.x - (core.Movement.FacingDirection * playerData.startOffset.x), cornerPos.y - playerData.startOffset.y);
        if(!lowLedge)
        {
            stopPos.Set(cornerPos.x + (core.Movement.FacingDirection * playerData.stopOffset.x), cornerPos.y + playerData.stopOffset.y);
        }
        else
        {
            stopPos.Set(cornerPos.x + (core.Movement.FacingDirection * playerData.lowStopOffset.x), cornerPos.y + playerData.lowStopOffset.y);
        }
        player.transform.position = startPos;

    }

    public override void Exit()
    {
        base.Exit();

        isHanging = false;
        isTouchingCeiling = false;
        lowLedge = false;
        if(isClimbing)
        {
            player.transform.position = stopPos;
            isClimbing = false;
        }
        
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(!isExitingState)
        {
            if(isAnimationFinished)
            {
                if(isTouchingCeiling)
                {
                    stateMachine.ChangeState(player.CrouchIdleState);
                }
                else
                {
                    stateMachine.ChangeState(player.IdleState);
                }
            }
            else
            {

                xInput = player.InputHandler.NormInputX;
                yInput = player.InputHandler.NormInputY;
                jumpInput = player.InputHandler.JumpInput;

                core.Movement.SetVelocityZero();
                player.transform.position = startPos;

                if((xInput == core.Movement.FacingDirection && isHanging && !isClimbing) || lowLedge)
                {
                    CheckForSpace();
                    isClimbing = true;
                    player.Anim.SetBool("climbLedge", true);                
                }
                else if (yInput == -1 && isHanging && !isClimbing)
                {
                    stateMachine.ChangeState(player.InAirState);
                }
                else if (jumpInput && !isClimbing)
                {
                    player.WallJumpState.DetermineWallJumpDirection(true);
                    stateMachine.ChangeState(player.WallJumpState);
                }
            }
        }
    }

    public override void PhysicsUpdate()
    {
        base.PhysicsUpdate();
    }

    public void SetDetectedPosition(Vector2 pos) => detectedPos = pos;

    private void CheckForSpace()
    {
        isTouchingCeiling = Physics2D.Raycast(cornerPos + (Vector2.up * 0.015f) + (Vector2.right * core.Movement.FacingDirection * 0.015f), Vector2.up, playerData.standColliderHeight, core.CollisionSenses.WhatIsGround);
        player.Anim.SetBool("isTouchingCeiling", isTouchingCeiling);
    }
    public Vector2 DetermineCornerPosition(bool lowLedge)
    {
        float xDist;
        float yDist;
        if (!lowLedge)
        {
            RaycastHit2D xHit = Physics2D.Raycast(core.CollisionSenses.WallCheck.position, Vector2.right * core.Movement.FacingDirection, core.CollisionSenses.WallCheckDistance, core.CollisionSenses.WhatIsGround);
            xDist = xHit.distance;
            workspace.Set((xDist + 0.015f) * core.Movement.FacingDirection, 0f);
            RaycastHit2D yHit = Physics2D.Raycast(core.CollisionSenses.LedgeCheckHorizontal.position + (Vector3)(workspace), Vector2.down, core.CollisionSenses.LedgeCheckHorizontal.position.y - (core.CollisionSenses.WallCheck.position.y - 0.5f), core.CollisionSenses.WhatIsGround);
            yDist = yHit.distance;
            workspace.Set(core.CollisionSenses.WallCheck.position.x + (xDist * core.Movement.FacingDirection), core.CollisionSenses.LedgeCheckHorizontal.position.y - yDist);
        }
        else
        {
            RaycastHit2D xHit = Physics2D.Raycast(core.CollisionSenses.LowWallCheck.position, Vector2.right * core.Movement.FacingDirection, core.CollisionSenses.WallCheckDistance, core.CollisionSenses.WhatIsGround);
            xDist = xHit.distance;
            workspace.Set((xDist + 0.015f) * core.Movement.FacingDirection, 0f);
            RaycastHit2D yHit = Physics2D.Raycast(core.CollisionSenses.LedgeCheckHorizontal.position + (Vector3)(workspace), Vector2.down, core.CollisionSenses.LedgeCheckHorizontal.position.y - (core.CollisionSenses.LowWallCheck.position.y - 0.5f), core.CollisionSenses.WhatIsGround);
            yDist = yHit.distance;
            workspace.Set(core.CollisionSenses.LowWallCheck.position.x + (xDist * core.Movement.FacingDirection), core.CollisionSenses.LedgeCheckHorizontal.position.y - yDist); 
        }
        return workspace;
    }

    public virtual void OnDrawGizmos() 
    {

//        Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * entityData.closeRangeActionDistance), 0.2f);
//        Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * entityData.minAgroDistance), 0.2f);
//        Gizmos.DrawWireSphere(playerCheck.position + (Vector3)(Vector2.right * entityData.maxAgroDistance), 0.2f);
    }
}
