using UnityEngine;

/// <summary>
/// 畑の土の部分に、「水をあと何回当てれば育つか」を小さなゲージで表示するクラス
/// 必要な回数（FarmPlot の _waterHitsToGrow）と同じ数だけ四角を横に並べ、当てた分だけ水色に塗る
/// ※FarmPlot と同じ GameObject に付ける。種まき済み・芽のときだけ表示する
/// </summary>
[RequireComponent(typeof(FarmPlot))]
public class FarmPlotWaterGauge : MonoBehaviour
{
    [Header("置き場所")]
    [Tooltip("ゲージを置く親（大きさが 1 倍の VisualRoot）")]
    [SerializeField] private Transform _gaugeParent;
    [Tooltip("親から見たゲージの中心の位置（下にずらすと土の中に入る）")]
    [SerializeField] private Vector2 _localPosition = new Vector2(0f, -0.5f);

    [Header("大きさ")]
    [Tooltip("ゲージ全体の最大の横幅（回数が多いときは、この幅に収まるよう四角を細くする）")]
    [SerializeField] private float _maxWidth = 1.6f;
    [Tooltip("四角1つの最大の横幅")]
    [SerializeField] private float _cellMaxWidth = 0.3f;
    [Tooltip("四角の高さ")]
    [SerializeField] private float _cellHeight = 0.12f;
    [Tooltip("四角どうしのすき間")]
    [SerializeField] private float _cellGap = 0.06f;

    [Header("色・描画順")]
    [Tooltip("水を当てた分の色")]
    [SerializeField] private Color _filledColor = new Color(0.3f, 0.75f, 1f, 1f);
    [Tooltip("まだ当てていない分の色")]
    [SerializeField] private Color _emptyColor = new Color(1f, 1f, 1f, 0.35f);
    [Tooltip("後ろの黒い板の色")]
    [SerializeField] private Color _backColor = new Color(0f, 0f, 0f, 0.55f);
    [Tooltip("描画順（土 -6 より手前、プレイヤー 5 より奥）")]
    [SerializeField] private int _sortingOrder = -3;

    /// <summary>四角に使う、1×1 の白い絵（全部の畑で1つを使い回す）</summary>
    private static Sprite _whiteSprite;

    private FarmPlot _farmPlot;
    /// <summary>ゲージ全体（表示・非表示をまとめて切り替える）</summary>
    private GameObject _gaugeRoot;
    /// <summary>後ろの黒い板</summary>
    private SpriteRenderer _back;
    /// <summary>並べた四角</summary>
    private SpriteRenderer[] _cells = new SpriteRenderer[0];
    /// <summary>いま表示している「当てた回数」（変わったときだけ塗り直す）</summary>
    private int _shownCount = -1;

    private void Awake()
    {
        _farmPlot = GetComponent<FarmPlot>();
        if (_gaugeParent == null)
        {
            _gaugeParent = transform;
        }

        _gaugeRoot = new GameObject("WaterGauge");
        _gaugeRoot.transform.SetParent(_gaugeParent, false);
        _gaugeRoot.transform.localPosition = _localPosition;
        _back = CreateRect("Back", _backColor, _sortingOrder);
        _gaugeRoot.SetActive(false);
    }

    private void Update()
    {
        // 種まき済み・芽のときだけ表示する（空・育ち切ったときは隠す）
        PlotState state = _farmPlot.PlotState;
        bool isGrowing = state == PlotState.Seeded || state == PlotState.Sprout;
        if (_gaugeRoot.activeSelf != isGrowing)
        {
            _gaugeRoot.SetActive(isGrowing);
        }

        if (!isGrowing) return;

        // 必要な回数が変わったら（Inspector で変えたときなど）、四角を作り直す
        if (_cells.Length != _farmPlot.WaterHitsToGrow)
        {
            BuildCells(_farmPlot.WaterHitsToGrow);
        }

        if (_shownCount != _farmPlot.WaterHitCount)
        {
            ShowCount(_farmPlot.WaterHitCount);
        }
    }

    /// <summary>
    /// 四角を count 個、横一列に並べる
    /// </summary>
    private void BuildCells(int count)
    {
        foreach (SpriteRenderer cell in _cells)
        {
            Destroy(cell.gameObject);
        }

        // 最大の横幅に収まるように、四角1つの幅を決める
        float cellWidth = (_maxWidth - _cellGap * (count - 1)) / count;
        cellWidth = Mathf.Min(cellWidth, _cellMaxWidth);
        float totalWidth = cellWidth * count + _cellGap * (count - 1);

        _cells = new SpriteRenderer[count];
        for (int i = 0; i < count; i++)
        {
            SpriteRenderer cell = CreateRect("Cell" + i, _emptyColor, _sortingOrder + 1);
            // 左端から順に並べる（ゲージの中心が 0 になるように）
            float x = -totalWidth / 2f + cellWidth / 2f + (cellWidth + _cellGap) * i;
            cell.transform.localPosition = new Vector3(x, 0f, 0f);
            cell.transform.localScale = new Vector3(cellWidth, _cellHeight, 1f);
            _cells[i] = cell;
        }

        // 後ろの板は、四角より少しだけ大きくする
        _back.transform.localScale = new Vector3(totalWidth + _cellGap * 2f, _cellHeight + _cellGap * 2f, 1f);
        _shownCount = -1;
    }

    /// <summary>
    /// 当てた回数の分だけ、左から水色に塗る
    /// </summary>
    private void ShowCount(int count)
    {
        _shownCount = count;
        for (int i = 0; i < _cells.Length; i++)
        {
            _cells[i].color = i < count ? _filledColor : _emptyColor;
        }
    }

    /// <summary>
    /// ゲージの中に、白い四角（色つき）を1つ作る
    /// </summary>
    private SpriteRenderer CreateRect(string objectName, Color color, int sortingOrder)
    {
        GameObject rect = new GameObject(objectName);
        rect.transform.SetParent(_gaugeRoot.transform, false);
        SpriteRenderer renderer = rect.AddComponent<SpriteRenderer>();
        renderer.sprite = GetWhiteSprite();
        renderer.color = color;
        renderer.sortingOrder = sortingOrder;
        return renderer;
    }

    /// <summary>
    /// 1×1 の白い絵を（まだなければ）作って返す。大きさ 1 の四角になる
    /// </summary>
    private static Sprite GetWhiteSprite()
    {
        if (_whiteSprite == null)
        {
            Texture2D texture = new Texture2D(1, 1);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            _whiteSprite = Sprite.Create(texture, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
        }

        return _whiteSprite;
    }
}
