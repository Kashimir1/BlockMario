using UnityEngine;

public class Uncle_DialogueState : DialogueState
{
    private Uncle uncle;

    public Uncle_DialogueState(Uncle uncle, FiniteStateMachine stateMachine, string animBoolName, D_DialogueState stateData)
        : base(uncle, stateMachine, animBoolName, stateData)
    {
        this.uncle = uncle;
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        if (isDialogueComplete)
        {
            stateMachine.ChangeState(uncle.idleState);  // Example transition after dialogue
        }
    }
}
