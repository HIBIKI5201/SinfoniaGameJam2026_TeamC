using UnityEngine;

/// <summary>
/// 害獣に荒らされた畑に置く「荒らされた跡」の目印（暗い赤茶のバツ印）
/// その畑にまた種がまかれたとき、または一定時間たったときに、少しずつ薄くなって消える
/// ※StageFieldDamageApplier が、空に戻した畑の上に作る
/// </summary>
public class DamagedPlotMarker : MonoBehaviour
{
    [Tooltip("自動で消えるまでの時間（秒）")]
    [SerializeField] private float _lifeTime = 12f;
    [Tooltip("消えるときに薄くなっていく時間（秒）")]
    [SerializeField] private float _fadeSeconds = 0.6f;
    [Tooltip("画面に映ったときに出す文字")]
    [SerializeField] private string _popupMessage = "荒らされた！";
    [Tooltip("画面に映ったときに出す文字の色")]
    [SerializeField] private Color _popupColor = new Color(0.85f, 0.27f, 0.21f);

    /// <summary>見張っている畑（種がまかれたら消す）</summary>
    private FarmPlot _plot;
    /// <summary>色を薄くするスプライト（バツ印の2本の棒）</summary>
    private SpriteRenderer[] _renderers;
    /// <summary>出てからの経過時間（秒）</summary>
    private float _elapsed = 0f;
    /// <summary>消え始めてからの時間（秒。-1 ならまだ消え始めていない）</summary>
    private float _fadeTimer = -1f;
    /// <summary>「荒らされた！」をもう出したか</summary>
    private bool _hasShownPopup = false;

    /// <summary>
    /// 見張る畑を設定する
    /// </summary>
    public void Setup(FarmPlot plot)
    {
        _plot = plot;
    }

    private void Awake()
    {
        _renderers = GetComponentsInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        ShowPopupWhenVisible();
        // 種がまかれた・時間が来た・畑が無くなった → 消え始める
        bool isReseeded = _plot == null || _plot.PlotState != PlotState.Empty;
        if (_fadeTimer < 0f && (isReseeded || _elapsed >= _lifeTime))
        {
            _fadeTimer = 0f;
        }

        if (_fadeTimer < 0f) return;
        _fadeTimer += Time.deltaTime;
        float alpha = 1f - Mathf.Clamp01(_fadeTimer / _fadeSeconds);
        foreach (SpriteRenderer spriteRenderer in _renderers)
        {
            Color color = spriteRenderer.color;
            color.a = alpha;
            spriteRenderer.color = color;
        }

        if (alpha <= 0f)
        {
            Destroy(gameObject);
        }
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
