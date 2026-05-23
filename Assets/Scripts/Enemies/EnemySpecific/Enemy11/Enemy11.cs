using UnityEngine;

public class Enemy11 : Entity, IStompable
{
    [Header("Flip")]
    [SerializeField] private float flipRotationZ = 180f;
    [SerializeField] private bool freezeAliveXAfterFlip = true;

    [Header("Damage")]
    [SerializeField] private float topHitDamageToPlayer = 1f;

    public bool IsFlipped { get; private set; }

    private Rigidbody2D aliveRb;

    public override void Awake()
    {
        base.Awake();
        if (aliveGO != null) aliveRb = aliveGO.GetComponent<Rigidbody2D>();
    }

    // SIDE CONTACT comes through here in your current system (the same way Enemy10 hurts you from the side)
    public override void EnemyDetected(Collider2D collision)
    {
        Player player = collision.GetComponentInParent<Player>();
        if (player == null) return;

        // If not flipped yet: SIDE should flip, NOT damage.
        if (!IsFlipped)
        {
            Flip();
            return;
        }

        // After flipped: behave like normal enemy contact (damage etc.)
        base.EnemyDetected(collision);
    }

    public void OnStomped()
    {
        // If flipped, stomps kill/flatten (like Enemy10)
        if (IsFlipped)
        {
            // If you have flattenedState, call it. Otherwise just destroy.
            // stateMachine.ChangeState(flattenedState);
            Destroy(gameObject);
        }
        // If not flipped, Player code should never call this (we’ll handle “top hurts player” in Player)
    }

    private void Flip()
    {
        if (IsFlipped) return;
        IsFlipped = true;

        if (aliveGO != null)
            aliveGO.transform.localRotation = Quaternion.Euler(0f, 0f, flipRotationZ);

        if (freezeAliveXAfterFlip && aliveRb != null)
        {
            aliveRb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
            aliveRb.velocity = Vector2.zero;
        }

        Debug.Log("[Enemy11] Flipped!", this);
    }

    // Helper so Player can ask “how much damage should top-hit do?”
    public float GetTopHitDamage() => topHitDamageToPlayer;
}
