using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Spike : MonoBehaviour
{
    [Tooltip("If true, touching the spike kills instantly. If false, applies damage.")]
    [SerializeField] private bool instantKill = true;

    [SerializeField] private float damage = 1f;

    private Collider2D col;

    private void Awake()
    {
        col = GetComponent<Collider2D>();
        col.isTrigger = true; // spikes should usually be triggers
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Your player collider might be on the root or child; this is safest:
        var player = other.GetComponentInParent<Player>();
        if (player == null) return;

        // Avoid double-triggering during death/respawn
        if (!player.IsAlive()) return;

        if (instantKill)
        {
            // Big damage to force death using your existing pipeline
            player.Damage(999999f);
        }
        else
        {
            player.Damage(damage);
        }
    }
}
