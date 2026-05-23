using UnityEngine;

public class PlayerSideBumpFlip : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private float radius = 0.18f;
    [SerializeField] private float xOffset = 0.45f;
    [SerializeField] private float yOffset = 0.0f;

    [SerializeField] private float minAbsXVelocity = 0.1f;
    [SerializeField] private float cooldown = 0.15f;

    private Player player;
    private Core core;
    private float lastFlipTime;

    private void Awake()
    {
        player = GetComponent<Player>();
        core = player != null ? player.Core : GetComponentInChildren<Core>();
    }

    private void Update()
    {
        if (player == null || core == null) return;
        if (!player.IsAlive()) return;
        if (core.Movement == null || core.CollisionSenses == null) return;

        if (Mathf.Abs(core.Movement.CurrentVelocity.x) < minAbsXVelocity) return;
        if (Time.time < lastFlipTime + cooldown) return;

        if (TryFlipOnSide(-1) || TryFlipOnSide(+1))
            lastFlipTime = Time.time;
    }

    private bool TryFlipOnSide(int dir)
    {
        Vector2 origin = (Vector2)transform.position + new Vector2(dir * xOffset, yOffset);
        LayerMask enemyMask = core.CollisionSenses.WhatIsEnemy;


Collider2D hit = Physics2D.OverlapCircle(origin, radius, enemyMask);
if (hit == null)
{
    Debug.Log("[SideFlip] No enemy hit", this);
    return false;
}

Debug.Log("[SideFlip] Hit collider: " + hit.name + " layer=" + LayerMask.LayerToName(hit.gameObject.layer), this);

var flippable = hit.GetComponentInParent<IFlipOnSideBump>();
Debug.Log("[SideFlip] flippable=" + (flippable != null), this);
        if (flippable == null) return false;
        if (flippable.IsFlipped) return false;

        flippable.FlipFromSide(player);
        return true;
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position + new Vector3(-xOffset, yOffset, 0f), radius);
        Gizmos.DrawWireSphere(transform.position + new Vector3(+xOffset, yOffset, 0f), radius);
    }
#endif
}