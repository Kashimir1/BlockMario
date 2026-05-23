using System.Collections.Generic;
using UnityEngine;

public class Lever : InteractiveObject
{
    [SerializeField]
    public List<string> linkedGateIds; // List of gate IDs this lever controls
    private List<Gate> linkedGates = new List<Gate>(); // Internal list to hold the references to actual gates

    public float gateRaiseAmount = 5.0f;
    public float gateLowerAmount = 5.0f;

    public override void Awake()
    {
        base.Awake();

        // Initialize components like Core, Animator, etc.
        aliveGO = transform.Find("Alive").gameObject;
        Core = aliveGO.GetComponentInChildren<Core>();
        Core.Initialize(Core);

        anim = aliveGO.GetComponent<Animator>();
        spriteRenderer = aliveGO.GetComponent<SpriteRenderer>();
        HitboxCollider = Core.GetComponentInChildren<BoxCollider2D>();

        anim.SetBool("isFlipped", isFlipped);
        InitializeLever();
    }

    public void InitializeLever()
    {
        // Find the gates in the scene based on their ID
        foreach (string gateId in linkedGateIds)
        {
            Gate gate = FindGateInScene(gateId);
            if (gate != null)
            {
                linkedGates.Add(gate);
            }
            else
            {
                Debug.LogWarning($"Gate with ID {gateId} not found in the current scene.");
            }
        }
    }

    private Gate FindGateInScene(string gateId)
    {
        Gate[] gates = FindObjectsOfType<Gate>();
        foreach (Gate gate in gates)
        {
            if (gate.gateId == gateId)
            {
                return gate;
            }
        }
        return null;
    }

    public override void Damage(float damage)
    {
        base.Damage(damage);
        FlipLever();
    }

    public void FlipLever()
    {
        SetFlip(true);
        EnableHitbox(false);
        isFlipped = !isFlipped;

        foreach (Gate gate in linkedGates)
        {
            if (gate != null)
            {
                Debug.Log($"Lever found Gate with ID: {gate.gateId}, flipping gate.");

                if (isFlipped)
                {
                    gate.RaiseGate(gateRaiseAmount);
                }
                else
                {
                    gate.LowerGate(gateLowerAmount);
                }
            }
        }

        // Update the global state for gates that may not be in the current scene
        foreach (string gateId in linkedGateIds)
        {
            if (!linkedGates.Exists(g => g.gateId == gateId))
            {
                // Gate is in another scene, update its state in GlobalStateManager
                Debug.LogWarning($"Gate with ID {gateId} not found in the current scene. Updating global state.");
                GlobalStateManager.Instance.SetState($"Gate_{gateId}", isFlipped);
            }
        }
    }

    public void SetFlippedState(bool flipped)
    {
        isFlipped = flipped;
    }

    public void SetRaiseAmount(float amount)
    {
        gateRaiseAmount = amount;
    }

    public void SetLowerAmount(float amount)
    {
        gateLowerAmount = amount;
    }
}
