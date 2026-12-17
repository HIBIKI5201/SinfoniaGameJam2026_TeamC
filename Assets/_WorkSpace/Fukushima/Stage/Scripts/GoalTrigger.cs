using UnityEngine;

/// <summary>
/// プレイヤーがゴールに入ったら「ゴール到達」を通知するクラス（1周につき1回だけ）
/// ※同じ GameObject に BoxCollider2D（Is Trigger = ON）を付けること
/// </summary>
[RequireComponent(typeof(BoxCollider2D))]
public class GoalTrigger : MonoBehaviour
{
    /// <summary>この周ですでにゴール通知を出したか（二重発火防止）</summary>
    private bool _hasTriggeredThisLap = false;

    private void OnEnable()
    {
        GameEvents.OnLapChanged += HandleLapChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnLapChanged -= HandleLapChanged;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_hasTriggeredThisLap) return;   // この周はもう通知済み
        // プレイヤーかどうか（ダメージを受ける窓口を持っている or Player タグ）
        bool isPlayer = other.TryGetComponent<IPlayerDamageable>(out _) || other.CompareTag("Player");
        if (!isPlayer) return;
        _hasTriggeredThisLap = true;
        GameEvents.RaiseLapGoalReached();
    }

    /// <summary>
    /// 次の周が始まったら、またゴールできるようにする
    /// </summary>
    private void HandleLapChanged(int currentLap, int maxLap)
    {
        _hasTriggeredThisLap = false;
    }
}
