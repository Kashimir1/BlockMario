using UnityEngine;

public class Uncle_PlayerDetectedState : PlayerDetectedState
{
    private Uncle npc;

    public Uncle_PlayerDetectedState(NPC nPC, FiniteStateMachine stateMachine, string animBoolName, D_PlayerDetected stateData, Uncle npc) : base(nPC, stateMachine, animBoolName, stateData)
    {
        this.npc = npc;
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (performCloseRangeAction && Input.GetKeyDown(KeyCode.E))
        {
            // If player interacts, start dialogue
            stateMachine.ChangeState(npc.dialogueState);
        }
        else if (!isPlayerInMaxAgroRange)
        {
            // If the player leaves the agro range, switch to idle or move state
            stateMachine.ChangeState(npc.moveState);
        }
        else if (!isDetectingLedge || isDetectingWall)
        {
            core.Movement.Flip();
            stateMachine.ChangeState(npc.moveState);
        }
    }
}
