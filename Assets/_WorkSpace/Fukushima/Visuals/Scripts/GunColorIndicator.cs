using UnityEngine;

/// <summary>
/// 選んでいる弾の種類に合わせて、銃のタンクの色を変えるクラス（種 = 黄 / 水 = 青 / 肥料 = 金緑）
/// ※色は ParabolicShooter の弾の色と同じものを使う
/// </summary>
public class GunColorIndicator : MonoBehaviour
{
    [Tooltip("弾の色を持っている ParabolicShooter")]
    [SerializeField] private ParabolicShooter _shooter;
    [Tooltip("色を変える銃のタンクの SpriteRenderer")]
    [SerializeField] private SpriteRenderer _tankRenderer;

    private void Awake()
    {
        // 最初は種の色にしておく（弾の選択の通知が来たら合わせる）
        ApplyColor(AmmoType.Seed);
    }

    private void OnEnable()
    {
        GameEvents.OnAmmoSelected += HandleAmmoSelected;
    }

    private void OnDisable()
    {
        GameEvents.OnAmmoSelected -= HandleAmmoSelected;
    }

    /// <summary>
    /// 弾の種類が切り替わったらタンクの色を変える
    /// </summary>
    private void HandleAmmoSelected(AmmoType ammoType)
    {
        ApplyColor(ammoType);
    }

    /// <summary>
    /// タンクを弾の色にする
    /// </summary>
    private void ApplyColor(AmmoType ammoType)
    {
        if (_shooter == null || _tankRenderer == null) return;
        _tankRenderer.color = _shooter.GetAmmoColor(ammoType);
    }
}
