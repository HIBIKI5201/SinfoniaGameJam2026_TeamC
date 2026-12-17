using UnityEngine;

/// <summary>
/// テスト用の的。弾が当たると、当たった弾の色に変わり、当たった回数を数える
/// ※Collider2D（Is Trigger = ON 推奨。プレイヤーの邪魔にならない）を付けること
/// </summary>
public class DummyBulletTarget : MonoBehaviour, IBulletTarget
{
    [Tooltip("色を変える見た目（空なら同じ GameObject から探す）")]
    [SerializeField] private SpriteRenderer _spriteRenderer;

    /// <summary>当たった回数</summary>
    private int _hitCount = 0;
    /// <summary>最後に当たった弾の種類</summary>
    private AmmoType _lastAmmoType;

    /// <summary>当たった回数</summary>
    public int HitCount => _hitCount;
    /// <summary>最後に当たった弾の種類</summary>
    public AmmoType LastAmmoType => _lastAmmoType;

    private void Awake()
    {
        if (_spriteRenderer == null)
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    public void OnHitByBullet(AmmoType ammoType)
    {
        _hitCount++;
        _lastAmmoType = ammoType;
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = GetColor(ammoType);
        }

        Debug.Log($"[DummyBulletTarget] {name} に {ammoType} が当たりました（{_hitCount}回目）");
    }

    /// <summary>
    /// 弾種ごとの色（弾の色と同じ）
    /// </summary>
    private Color GetColor(AmmoType ammoType)
    {
        if (ammoType == AmmoType.Seed)
        {
            return new Color(1f, 0.85f, 0.2f);
        }

        if (ammoType == AmmoType.Water)
        {
            return new Color(0.2f, 0.6f, 1f);
        }

        return new Color(0.65f, 0.8f, 0.2f);
    }
}
