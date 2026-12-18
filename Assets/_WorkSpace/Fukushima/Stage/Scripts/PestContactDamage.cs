using UnityEngine;

/// <summary>
/// 害獣にプレイヤーがぶつかったら、プレイヤーの体力を減らすクラス（岩と同じしくみ）
/// ※害獣の Prefab（トリガーの当たり判定がある GameObject）に付ける
/// ※ぶつかったあとの数秒はプレイヤーが無敵になるので、続けて何回も減ることはない
/// </summary>
public class PestContactDamage : MonoBehaviour
{
    [Tooltip("ぶつかったときに減らす体力")]
    [SerializeField] private int _damage = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // ぶつかった相手が「ダメージを受けられるもの（プレイヤー）」なら体力を減らす
        if (other.TryGetComponent(out IPlayerDamageable player))
        {
            player.TakeDamage(_damage);
        }
    }
}
