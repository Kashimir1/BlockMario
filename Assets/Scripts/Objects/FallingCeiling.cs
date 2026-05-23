using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FallingCeiling : InteractiveObject
{
    [SerializeField]
    public GameObject collisionPoint;
    [SerializeField]
    public GameObject collateralDamage; // You can still use this if the reference is set in the inspector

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
    }

    public override void Damage(float damage)
    {
        // Custom damage logic (if any)
    }

    public void FullyOpen()
    {
        // Find the crystal by prefabName
        if (collateralDamage == null)
        {
            InteractiveObject[] allInteractiveObjects = GameObject.FindObjectsOfType<InteractiveObject>();

            foreach (InteractiveObject obj in allInteractiveObjects)
            {
                if (obj.prefabName == "Crystal")
                {
                    collateralDamage = obj.gameObject;
                    break;
                }
            }
        }

        // Ensure the crystal was found before attempting to damage it
        if (collateralDamage != null)
        {
            collateralDamage.GetComponent<InteractiveObject>().Damage(1.0f);
        }
        else
        {
            Debug.LogWarning("Crystal not found! Please check that the Crystal GameObject exists and has the correct prefabName.");
        }

        Debug.Log("Gate is fully opened!");
        StartCoroutine(MoveGate(new Vector3(0, -16.0f, 0)));
        soundManager.EmitSound(transform.position, interactiveObjectData.soundRange);

        GlobalStateManager.Instance.SetState("CeilingFallen", true);
    }


    private IEnumerator MoveGate(Vector3 moveAmount)
    {
        Vector3 targetPosition = transform.position + moveAmount;
        float moveSpeed = interactiveObjectData.moveSpeed;

        while (transform.position != targetPosition)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null; // Wait for the next frame
        }

        // Emit sound after the movement stops
        soundManager.EmitSound(collisionPoint.transform.position, interactiveObjectData.soundRange);
    }

    public override void Knockback(Vector2 angle, float strength, int direction)
    {
        base.Knockback(angle, strength, direction);
        // Knock the player back when the platform is hit
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            int knockbackDirection = player.Core.Movement.FacingDirection * -1; // Reverse the direction
            player.Knockback(angle, strength / 5, knockbackDirection);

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
}
