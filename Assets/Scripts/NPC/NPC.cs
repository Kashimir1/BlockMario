using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class NPC : GameEntityBase
{
    protected FiniteStateMachine stateMachine;
    [SerializeField]
    protected Transform playerCheck;
    protected Player player;
    [SerializeField]
    public new string prefabName;

    protected bool playerInRange;
    public virtual int CurrentSectionIndex { get; protected set; } // Use this property

    protected bool dialogueTriggered = false;
    protected DialogueSection currentSection;

    public override void Awake()
    {
        base.Awake();
        Debug.Log($"NPC Awake: {name}");

        aliveGO = transform.Find("Alive").gameObject;
        Core = aliveGO.GetComponentInChildren<Core>();
        Core.Initialize(Core);

        anim = aliveGO.GetComponent<Animator>();
        atsm = aliveGO.GetComponent<AnimationToStateMachine>();

        stateMachine = new FiniteStateMachine();
        player = FindObjectOfType<Player>();

        if (player == null)
        {
            Debug.LogError($"{name}: Player not found in the scene.");
        }
    }

    public override void Update()
    {
        base.Update();
        // Here you can put any NPC-specific update logic related to their dialogue, position, or interaction.
    }

    public override void EnemyDetected(Collider2D collision)
    {
        // NPCs may not have any behavior for detecting enemies, but override if necessary.
    }
    public virtual bool IsPlayerOnRight()
    {
        // Return true or false based on some logic, or override in derived classes
        return aliveGO.transform.position.x < player.transform.position.x;
    }
    public override GameObject GetDeathChunkParticle()
    {
        return null; // NPCs may not have death particles, but override if necessary.
    }

    // Mark SetDialogueState as virtual to allow overriding in derived classes like Uncle
    public virtual void SetDialogueState(int sectionIndex)
    {
        this.CurrentSectionIndex = sectionIndex;
        Debug.Log($"Set dialogue state for {name}, Loaded Section Index: {sectionIndex}");
    }

    public virtual int GetCurrentSectionIndex()
    {
        return CurrentSectionIndex;  // Use the property `CurrentSectionIndex`
    }
}
