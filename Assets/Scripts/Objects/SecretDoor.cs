using UnityEngine;

public class SecretDoor : InteractiveObject
{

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
        if (requiredHits == 1)
        {
            soundManager.EmitSound(transform.position, interactiveObjectData.soundRange);
        }
        base.Damage(damage);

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
    public void Break()
    {
        isFlipped = !isFlipped;
    }

    public void SetFlippedState(bool flipped)
    {
        isFlipped = flipped;
    }







    
}
