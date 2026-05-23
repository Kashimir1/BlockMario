using UnityEngine;

public class FlipOnPlayerTouch : MonoBehaviour
{
    private Enemy11 enemy;

    private void Awake()
    {
        enemy = GetComponentInParent<Enemy11>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponentInParent<Player>();
        if (player == null) return;

        //enemy.TryFlipFromSideTrigger(player);
    }
}
