using UnityEngine;

public class Platform : MonoBehaviour, IKnockbackable
{
    public void Knockback(Vector2 angle, float strength, int direction)
    {
        // Knock the player back when the platform is hit
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            int knockbackDirection = player.Core.Movement.FacingDirection * -1; // Reverse the direction
            player.Knockback(angle, strength/5, knockbackDirection);

            // Emit sound from the offset WallCheck position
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

    public Entity GetEntity(IKnockbackable knockbackable) { return null; }
    public Player GetPlayer(IKnockbackable knockbackable) { return null; }
    public InteractiveObject GetInteractiveObject(IKnockbackable knockbackable) { return null; }
    public bool IsPlayer() { return false; }
    public bool IsEnemy() { return false; }
    public bool IsInteractiveObject() { return false; }
    public Core GetCore(IKnockbackable knockbackable) { return null; }
}
