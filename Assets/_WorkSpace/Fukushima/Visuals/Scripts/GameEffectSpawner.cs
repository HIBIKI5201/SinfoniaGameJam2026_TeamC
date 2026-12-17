using UnityEngine;

/// <summary>
/// 作物を収穫したときに、その場所へしぶきの演出（金色）を出すクラス
/// ※GameScene に1つ置く
/// </summary>
public class GameEffectSpawner : MonoBehaviour
{
    [Tooltip("収穫したときに出す演出（SplashHitEffect）")]
    [SerializeField] private OneShotSpriteEffect _harvestEffectPrefab;
    [Tooltip("収穫の演出の色")]
    [SerializeField] private Color _harvestColor = new Color(1f, 0.85f, 0.3f);
    [Tooltip("収穫の演出の大きさ（倍率）")]
    [SerializeField] private float _harvestEffectScale = 1.5f;
    [Tooltip("収穫した位置から、演出をどれだけ上にずらすか")]
    [SerializeField] private float _harvestOffsetY = 0.3f;

    private void OnEnable()
    {
        GameEvents.OnCropHarvested += HandleCropHarvested;
    }

    private void OnDisable()
    {
        GameEvents.OnCropHarvested -= HandleCropHarvested;
    }

    /// <summary>
    /// 収穫されたら、収穫した位置に金色のしぶきを出す
    /// </summary>
    private void HandleCropHarvested(int rewardAmount, Vector3 worldPos)
    {
        if (_harvestEffectPrefab == null) return;
        Vector3 position = worldPos + new Vector3(0f, _harvestOffsetY, 0f);
        // 自分の子として作る（シーンを切り替えるときに、ほかのシーンへ作られないようにする）
        OneShotSpriteEffect effect = Instantiate(_harvestEffectPrefab, position, Quaternion.identity, transform);
        effect.transform.localScale = Vector3.one * _harvestEffectScale;
        effect.SetColor(_harvestColor);
    }
}
