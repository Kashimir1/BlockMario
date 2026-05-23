using UnityEngine;

public class DialogueState : State
{
    protected D_DialogueState stateData;
    protected DialogueManager dialogueManager;
    protected bool isDialogueComplete;
    protected Player player;
    private bool inputProcessed;
    private Uncle uncle;

    public DialogueState(GameEntityBase entity, FiniteStateMachine stateMachine, string animBoolName, D_DialogueState stateData)
        : base(entity, stateMachine, animBoolName)
    {
        this.stateData = stateData;
        player = GameObject.FindObjectOfType<Player>();
        uncle = entity as Uncle;
    }

    public override void Enter()
    {
        base.Enter();
        isDialogueComplete = false;
        inputProcessed = true;

        // Retrieve DialogueManager instance in Enter(), in case it wasn't available at construction time.
        dialogueManager = DialogueManager.Instance;
        if (dialogueManager == null)
        {
            Debug.LogError("DialogueManager instance is null in DialogueState Enter!");
            return;
        }

        player.InputHandler.LockMovementInputs(); // Lock movement inputs
        player.InputHandler.LockActionInputs();   // Lock action inputs

        entity.Core.Movement.FacePlayer();
    }

    public override void Exit()
    {
        base.Exit();
        isDialogueComplete = false;
        inputProcessed = false;

        player.InputHandler.UnlockMovementInputs(); // Unlock movement inputs
        player.InputHandler.UnlockActionInputs();   // Unlock action inputs
    }

    public override void LogicUpdate()
    {
        base.LogicUpdate();

        // Allow On Enter sections to overwrite repeatable sections
        if (uncle != null && uncle.ShouldOverwriteWithNextSection())
        {
            uncle.AdvanceToNextSection();
            uncle.StartDialogue();
            return;
        }

        if (!inputProcessed && player.InputHandler.InteractionInput)
        {
            if (dialogueManager.IsDisplayingSentence())
            {
                dialogueManager.FullyRevealSentence(); // Reveal the sentence fully if it's still typing
            }
            else
            {
                dialogueManager.DisplayNextSentence(); // Otherwise, go to the next sentence
            }

            inputProcessed = true;
            //player.InputHandler.UseInteractionInput(); // Mark input as used

            if (dialogueManager.IsDialogueComplete())
            {
                isDialogueComplete = true;

                // Only advance if the current section is not repeatable
                if (!uncle.CurrentSectionIsRepeatable())
                {
                    uncle.AdvanceToNextSection();
                }
                else
                {
                    uncle.ResetDialogueTrigger();
                }
            }
        }

        if (!player.InputHandler.InteractionInput)
        {
            inputProcessed = false;
        }
    }

}
