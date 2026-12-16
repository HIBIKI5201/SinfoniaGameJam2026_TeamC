using UnityEngine;

public class RockObstacle : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<IPlayerDamageable>(out var player))
        {
            player.TakeDamage(1);
        }
    }
}
