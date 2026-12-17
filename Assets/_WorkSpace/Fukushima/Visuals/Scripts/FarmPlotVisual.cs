using SymphonyFramework.FermataModule;
using UnityEngine;

/// <summary>
/// 畑（FarmPlot）の成長段階に合わせて、作物のドット絵を切り替えるクラス
/// ※FarmPlot と同じ GameObject に付ける。FarmPlot が色を変える自分の SpriteRenderer（白い四角）は非表示にする
/// ※育ち切った（Grown）ときは作物を上下にはねさせて「収穫できる！」と知らせる
/// </summary>
[RequireComponent(typeof(FarmPlot))]
public class FarmPlotVisual : MonoBehaviour, IGameplayPausable
{
    [Header("作物を表示する場所")]
    [Tooltip("作物の絵を出す SpriteRenderer（子の CropVisual。土の上に並べる）")]
    [SerializeField] private SpriteRenderer[] _cropRenderers;

    [Header("成長段階の絵（Empty のときは作物を消す）")]
    [Tooltip("種をまいたとき（Seeded）の絵")]
    [SerializeField] private Sprite _seededSprite;
    [Tooltip("芽が出たとき（Sprout）の絵")]
    [SerializeField] private Sprite _sproutSprite;
    [Tooltip("育ち切ったとき（Grown）の絵")]
    [SerializeField] private Sprite _grownSprite;

    [Header("育ち切ったときのはね方")]
    [Tooltip("はねる高さ（ワールド座標）")]
    [SerializeField] private float _bounceHeight = 0.12f;
    [Tooltip("はねる速さ（1秒あたりの回数の目安）")]
    [SerializeField] private float _bounceSpeed = 2.5f;

    private FarmPlot _farmPlot;
    /// <summary>FarmPlot が色を変える SpriteRenderer（非表示にする）</summary>
    private SpriteRenderer _plotRenderer;
    /// <summary>今表示している成長段階</summary>
    private PlotState _shownState = PlotState.Empty;
    /// <summary>作物の最初の位置（はねたあとに戻す位置）</summary>
    private Vector3[] _cropBasePositions;
    /// <summary>はね始めてからの時間（秒）</summary>
    private float _bounceTimer = 0f;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;

    private void Awake()
    {
        _farmPlot = GetComponent<FarmPlot>();
        // 白い四角（FarmPlot が黒・赤・青に塗る）は見せない。当たり判定はそのまま残る
        _plotRenderer = GetComponent<SpriteRenderer>();
        if (_plotRenderer != null)
        {
            _plotRenderer.enabled = false;
        }

        _cropBasePositions = new Vector3[_cropRenderers.Length];
        for (int i = 0; i < _cropRenderers.Length; i++)
        {
            _cropBasePositions[i] = _cropRenderers[i].transform.localPosition;
        }

        ShowState(_farmPlot.PlotState);
    }

    private void OnEnable()
    {
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        Fermata.Unregister(this);
    }

    private void Update()
    {
        // 成長段階が変わったら絵を切り替える（ポーズ中でも、見た目は今の段階に合わせておく）
        if (_farmPlot.PlotState != _shownState)
        {
            ShowState(_farmPlot.PlotState);
        }

        if (_isPaused || _shownState != PlotState.Grown) return;
        // 育ち切っている間だけ、ぴょんぴょんはねる
        _bounceTimer += Time.deltaTime;
        float height = Mathf.Abs(Mathf.Sin(_bounceTimer * _bounceSpeed * Mathf.PI)) * _bounceHeight;
        SetCropOffset(height);
    }

    public void Pause()
    {
        _isPaused = true;
    }

    public void Resume()
    {
        _isPaused = false;
    }

    /// <summary>
    /// 成長段階に合った絵を表示する（Empty なら作物を消す）
    /// </summary>
    private void ShowState(PlotState state)
    {
        _shownState = state;
        Sprite sprite = null;
        switch (state)
        {
            case PlotState.Seeded:
                sprite = _seededSprite;
                break;
            case PlotState.Sprout:
                sprite = _sproutSprite;
                break;
            case PlotState.Grown:
                sprite = _grownSprite;
                break;
        }

        foreach (SpriteRenderer crop in _cropRenderers)
        {
            crop.sprite = sprite;
            crop.enabled = sprite != null;
        }

        // はねるのをやめて元の高さに戻す
        _bounceTimer = 0f;
        SetCropOffset(0f);
    }

    /// <summary>
    /// 作物の足元を元の位置（土の上面）にそろえ、そこから height だけ上にずらす
    /// </summary>
    private void SetCropOffset(float height)
    {
        for (int i = 0; i < _cropRenderers.Length; i++)
        {
            SpriteRenderer crop = _cropRenderers[i];
            // 絵の中心が基準点なので、絵の高さの半分だけ持ち上げて足元を土の上面に合わせる
            float halfHeight = 0f;
            if (crop.sprite != null)
            {
                halfHeight = crop.sprite.bounds.extents.y;
            }

            // 親の縦の大きさ（scale）で割って、ワールドの高さと同じだけ動かす
            float localHeight = (halfHeight + height) / crop.transform.parent.lossyScale.y;
            crop.transform.localPosition = _cropBasePositions[i] + new Vector3(0f, localHeight, 0f);
        }
    }
}
