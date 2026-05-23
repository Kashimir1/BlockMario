using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDashState : PlayerAbilityState
{
    public bool CanDash { get; private set;}
    private float lastDashTime;

    private Vector2 dashDirection;
    private Vector2 lastAIPos;
    
    public PlayerDashState(Player player, PlayerStateMachine stateMachine, PlayerData playerData, string animBoolName) : base(player, stateMachine, playerData, animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        CanDash = false;
        player.InputHandler.UseDashInput();

        dashDirection = Vector2.right * core.Movement.FacingDirection;
        startTime = Time.time;
        player.Rb.drag = playerData.drag;
        PlaceAfterImage();
        core.Movement.SetVelocityX(playerData.dashVelocityX*core.Movement.FacingDirection);
        core.Movement.SetVelocityY(playerData.dashVelocityY);
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();
        if(!isExitingState)
        {
            player.Anim.SetFloat("yVelocity", core.Movement.CurrentVelocity.y);
            player.Anim.SetFloat("xVelocity", Mathf.Abs(core.Movement.CurrentVelocity.x));
            core.Movement.SetVelocityX(playerData.dashVelocityX*core.Movement.FacingDirection);
            core.Movement.SetVelocityY(playerData.dashVelocityY);
            CheckIfShouldPlaceAfterImage();
            if(Time.time >= startTime + playerData.dashTime)
            {
                player.Rb.drag = 0f;
                isAbilityDone = true;
                lastDashTime = Time.time;
            }
        }
    }
    private void PlaceAfterImage()
    {
        PlayerAfterImagePool.Instance.GetFromPool();
        lastAIPos = player.transform.position;
    }
    private void CheckIfShouldPlaceAfterImage()
    {
        if(Vector2.Distance(player.transform.position, lastAIPos) >= playerData.distBetweenAfterImages)
        {
            PlaceAfterImage();
        }

    }
    public bool CheckIfCanDash()
    {
        return CanDash && Time.time >= lastDashTime + playerData.dashCooldown;
    }
    public void ResetCanDash() => CanDash = true;

}
