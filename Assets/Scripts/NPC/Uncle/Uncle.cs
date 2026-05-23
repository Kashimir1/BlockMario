using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Uncle : NPC
{
    public Uncle_IdleState idleState { get; private set; }
    public Uncle_MoveState moveState { get; private set; }
    public Uncle_PlayerDetectedState playerDetectedState { get; private set; }
    public Uncle_DialogueState dialogueState { get; private set; }

    [SerializeField]
    private D_IdleState idleStateData;
    [SerializeField]
    private D_MoveState moveStateData;
    [SerializeField]
    private D_PlayerDetected playerDetectedData;
    [SerializeField]
    private D_DialogueState dialogueStateData;

    public int currentSectionIndex = 0;
    private DialogueManager dialogueManager;

    public override void Awake()
    {
        base.Awake();

        // Initialize the dialogueManager in Awake
        dialogueManager = FindObjectOfType<DialogueManager>();
        if (dialogueManager == null)
        {
            Debug.LogError($"{name}: dialogueManager not found in Awake!");
        }

        // Initialize all necessary states
        idleState = new Uncle_IdleState(this, stateMachine, "idle", idleStateData, this);
        moveState = new Uncle_MoveState(this, stateMachine, "move", moveStateData, this);
        playerDetectedState = new Uncle_PlayerDetectedState(this, stateMachine, "playerDetected", playerDetectedData, this);
        dialogueState = new Uncle_DialogueState(this, stateMachine, "dialogue", dialogueStateData);

        stateMachine.Initialize(idleState);  // Start with idle state
    }


    public override void Start()
    {
        base.Start();
        dialogueManager = FindObjectOfType<DialogueManager>();

        // Log the starting section index for clarity
        Debug.Log($"{name} started with Section Index: {currentSectionIndex}");

        if (dialogueStateData != null && currentSectionIndex < dialogueStateData.sections.Count)
        {
            currentSection = dialogueStateData.sections[currentSectionIndex];
            // Pre-load the dialogue
            dialogueManager?.PreLoadDialogue(dialogueStateData, GetPlayerIsOnRight(), currentSectionIndex);
        }
    }

    public override void Update()
    {
        base.Update();
        stateMachine.currentState.LogicUpdate();

        if (playerInRange && dialogueStateData != null && !dialogueTriggered)
        {
            currentSection = dialogueStateData.sections[currentSectionIndex]; // Update the current section

            if (ShouldOverwriteWithNextSection())
            {
                AdvanceToNextSection();
                StartDialogue();
                return;
            }

            if (currentSection.triggerType == DialogueTriggerType.OnInteract && player.InputHandler.InteractionInput)
            {
                StartDialogue();
            }
            else if (currentSection.triggerType == DialogueTriggerType.OnEnter && IsPlayerInRangeForSection(currentSection))
            {
                StartDialogue();
            }
        }
    }

    private bool IsPlayerInRangeForSection(DialogueSection section)
    {
        float distanceToPlayer = Vector2.Distance(aliveGO.transform.position, player.transform.position);
        return distanceToPlayer <= section.triggerDistance;
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();
        stateMachine.currentState.PhysicsUpdate();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    // Start the dialogue with the current section index
    public void StartDialogue()
    {
        if (dialogueStateData != null)
        {
            dialogueTriggered = true;
            Core.Movement.FacePlayer();  // Face the player
            dialogueManager?.StartDialogue(dialogueStateData, GetPlayerIsOnRight(), currentSectionIndex); // Add null check
            stateMachine.ChangeState(dialogueState);
        }
        else
        {
            Debug.LogWarning("Dialogue state data is null!");
        }
    }

    private bool GetPlayerIsOnRight()
    {
        return aliveGO.transform.position.x < player.transform.position.x;
    }

    public void AdvanceToNextSection()
    {
        Debug.Log("Advancing to Next Section");
        Debug.Log($"Before Advancing: {currentSectionIndex}");

        if (currentSectionIndex + 1 < dialogueStateData.sections.Count)
        {
            currentSectionIndex++;
        }
        else if (currentSection.isRepeatable)
        {
            dialogueTriggered = false;
        }
        else
        {
            currentSectionIndex = dialogueStateData.sections.Count - 1; // Stay on the last section if at the end
        }

        Debug.Log($"After Advancing: {currentSectionIndex}");

        currentSection = dialogueStateData.sections[currentSectionIndex];
        dialogueTriggered = false;

        dialogueManager?.PreLoadDialogue(dialogueStateData, GetPlayerIsOnRight(), currentSectionIndex); // Add null check
    }

    // Override SetDialogueState to handle setting dialogue state when loading
    public override void SetDialogueState(int sectionIndex)
    {
        base.SetDialogueState(sectionIndex);

        Debug.Log($"[SetDialogueState] Setting currentSectionIndex to {sectionIndex} for {name}");
        currentSectionIndex = sectionIndex;

        if (dialogueStateData != null)
        {
            // Pre-load the dialogue to make sure it's ready
            dialogueManager.PreLoadDialogue(dialogueStateData, GetPlayerIsOnRight(), sectionIndex);
            Debug.Log($"[SetDialogueState] Preloading dialogue for {name}, Section Index: {sectionIndex}");
        }
        else
        {
            Debug.LogError($"{name}: dialogueStateData is null in SetDialogueState!");
        }
    }

    // Method to decide if the next section should overwrite the current one
    public bool ShouldOverwriteWithNextSection()
    {
        if (currentSectionIndex + 1 < dialogueStateData.sections.Count)
        {
            DialogueSection nextSection = dialogueStateData.sections[currentSectionIndex + 1];
            float distanceToPlayer = Vector2.Distance(aliveGO.transform.position, player.transform.position);

            if (nextSection.triggerType == DialogueTriggerType.OnEnter && distanceToPlayer <= nextSection.triggerDistance)
            {
                return true;
            }
        }
        return false;
    }

    public bool CurrentSectionIsRepeatable()
    {
        return dialogueStateData.sections[currentSectionIndex].isRepeatable;
    }

    public void ResetDialogueTrigger()
    {
        dialogueTriggered = false;
    }
}
