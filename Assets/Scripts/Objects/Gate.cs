using UnityEngine;
using System.Collections;

public class Gate : InteractiveObject
{
    public string gateId; // Unique identifier for the gate
    public Vector3 closedPosition; // Store the original closed position of the gate
    public float openOffset = 5.0f; // The distance the gate should move when it opens

        // On start, sync with GlobalStateManager
    public override void Start()
    {
        base.Start();

        Debug.Log($"[Gate Start] Gate ID: {gateId}, Initial Position: {transform.position}, Closed Position: {closedPosition}");

        // On start, sync with GlobalStateManager
        bool isOpen = GlobalStateManager.Instance.GetState($"Gate_{gateId}");
        SetGateState(isOpen);

        Debug.Log($"[Gate Start] Gate ID: {gateId}, Position after SetGateState: {transform.position}");
    }

    private void SetGateState(bool isOpen)
    {
        if (isOpen)
        {
            // Set the gate to the open position directly
            transform.position = closedPosition + new Vector3(0, openOffset, 0);
        }
        else
        {
            // Set the gate to the closed position directly
            transform.position = closedPosition;
        }

        Debug.Log($"[SetGateState] Gate ID: {gateId}, Position set to: {transform.position}");
    }
    
    public void RaiseGate(float amount)
    {
        StartCoroutine(MoveGate(new Vector3(0, amount, 0)));
        GlobalStateManager.Instance.SetState($"Gate_{gateId}", true);
    }

    public void LowerGate(float amount)
    {
        StartCoroutine(MoveGate(new Vector3(0, -amount, 0)));
        GlobalStateManager.Instance.SetState($"Gate_{gateId}", false);
    }

    private IEnumerator MoveGate(Vector3 moveAmount)
    {
        Vector3 targetPosition = transform.position + moveAmount;
        float currentSpeed = interactiveObjectData.moveSpeed;

        while (Vector3.Distance(transform.position, targetPosition) > interactiveObjectData.smashThreshold)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);
            yield return null; // Wait for the next frame
        }

        transform.position = targetPosition;

        Debug.Log($"[MoveGate] Gate ID: {gateId}, Final Position after movement: {transform.position}");

        // Emit sound after the movement stops
        soundManager.EmitSound(transform.position, interactiveObjectData.soundRange);
    }

    public void FullyOpen()
    {
        // Logic for fully opening the gate, such as moving it out of the way
        Debug.Log("Gate is fully opened!");
        StartCoroutine(MoveGate(new Vector3(0, 5.0f, 0)));
        GlobalStateManager.Instance.SetState($"Gate_{gateId}", true);
        soundManager.EmitSound(transform.position, interactiveObjectData.soundRange);
    }

    public override void Knockback(Vector2 angle, float strength, int direction)
    {
        base.Knockback(angle,strength,direction);
        // Knock the player back when the platform is hit
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            int knockbackDirection = player.Core.Movement.FacingDirection * -1; // Reverse the direction
            player.Knockback(angle, strength/5, knockbackDirection);

            Vector3 collisionPoint = CalculateOffsetPosition(player);
            EmitSound(collisionPoint);
        }
    }
    private Vector3 CalculateOffsetPosition(Player player)
    {
        // Get the WallCheck position
        Vector3 wallCheckPosition = player.Core.CollisionSenses.WallCheck.position;

        // Calculate the offset position by moving 2 units towards the player's facing direction
        Vector3 offset = new Vector3(player.Core.Movement.FacingDirection * 1f, 0f, 0f);

        // Return the new position
        return wallCheckPosition + offset;
    }

    private void EmitSound(Vector3 position)
    {
        // Find the SoundManager in the scene
        SoundManager soundManager = FindObjectOfType<SoundManager>();
        if (soundManager != null)
        {
            soundManager.EmitSound(position, /* distance */ 5.0f);
        }
    }
    // Add Gizmo to visualize sound range
    private void OnDrawGizmosSelected()
    {
        // Only draw when selected in the editor
        if (interactiveObjectData != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, interactiveObjectData.soundRange);
        }
    }
}
