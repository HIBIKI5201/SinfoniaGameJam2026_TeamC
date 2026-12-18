using UnityEngine;

/// <summary>
/// 害獣に荒らされた畑に置く「荒廃した畑」の目印（暗い枯れ土・ひび割れ・赤茶のバツ印・枯れ草）
/// 荒らされた畑には二度と種をまけないので、ゲームが終わるまでずっと残す
/// ※StageFieldDamageApplier が、荒らした畑の上に作る
/// ※カメラに映った最初の1回だけ、その場所に「荒らされた！」を出す
/// </summary>
public class DamagedPlotMarker : MonoBehaviour
{
    [Tooltip("画面に映ったときに出す文字")]
    [SerializeField] private string _popupMessage = "荒らされた！";
    [Tooltip("画面に映ったときに出す文字の色")]
    [SerializeField] private Color _popupColor = new Color(0.85f, 0.27f, 0.21f);

    /// <summary>絵（スプライト）をまとめたもの（画面に映ったかの判定に使う）</summary>
    private SpriteRenderer[] _renderers;
    /// <summary>「荒らされた！」をもう出したか</summary>
    private bool _hasShownPopup = false;

    private void Awake()
    {
        _renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        ShowPopupWhenVisible();
    }

    /// <summary>
    /// カメラに映った最初の1回だけ、その場所に「荒らされた！」を出す
    /// （周回が変わった直後はカメラがまだゴール側にいるため、映ってから出す）
    /// </summary>
    private void ShowPopupWhenVisible()
    {
        if (_hasShownPopup || _renderers.Length == 0 || !_renderers[0].isVisible) return;
        _hasShownPopup = true;
        HarvestPopupSpawner popupSpawner = FindFirstObjectByType<HarvestPopupSpawner>();
        if (popupSpawner != null)
        {
            popupSpawner.ShowPopup(_popupMessage, _popupColor, transform.position);
        }
    }
}
