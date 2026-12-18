using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 四角（セル）を横に並べて作る、平らな区切りゲージ（uGUI 版）
/// 暗い板の上に、同じ幅の四角をすき間をあけて並べ、たまった分だけ色を塗る（畑の水ゲージと同じ見た目）
/// ・SetCellCount：四角の数を決める（数が変わったときだけ並べ直す）
/// ・SetFilledCount / SetRatio：塗る数を決める
/// ※このスクリプトを付けたオブジェクトの Image が、後ろの暗い板になる
/// </summary>
public class SegmentGaugeView : MonoBehaviour
{
    [Header("見た目")]
    [Tooltip("後ろの暗い板になる Image（このオブジェクト自身の Image。スプライトは空にして無地にする）")]
    [SerializeField] private Image _backImage;
    [Tooltip("後ろの暗い板の色")]
    [SerializeField] private Color _backColor = new Color(0f, 0f, 0f, 0.55f);
    [Tooltip("塗った四角の色")]
    [SerializeField] private Color _filledColor = new Color(0.3f, 0.75f, 1f, 1f);
    [Tooltip("まだ塗っていない四角の色")]
    [SerializeField] private Color _emptyColor = new Color(1f, 1f, 1f, 0.35f);

    [Header("並べ方")]
    [Tooltip("四角どうしのすき間（ピクセル）")]
    [SerializeField] private float _cellGap = 4f;
    [Tooltip("板のふちと四角のあいだの余白（ピクセル）")]
    [SerializeField] private float _padding = 4f;
    [Tooltip("最初に並べる四角の数（SetCellCount で呼ばれるまでの数）")]
    [SerializeField] private int _initialCellCount = 5;

    [Header("自動で作られるもの（手で編集しない）")]
    [Tooltip("並んでいる四角の Image")]
    [SerializeField] private Image[] _cells = new Image[0];

    /// <summary>いま塗っている四角の数</summary>
    private int _filledCount = 0;

    private void Awake()
    {
        // プレハブに四角が無いときだけ、ここで並べる
        if (_cells == null || _cells.Length == 0)
        {
            Build(_initialCellCount);
        }

        Repaint();
    }

    /// <summary>
    /// 四角の数を決める（今と同じ数なら何もしない）
    /// </summary>
    public void SetCellCount(int count)
    {
        count = Mathf.Max(1, count);
        if (_cells != null && _cells.Length == count)
        {
            return;
        }

        Build(count);
    }

    /// <summary>
    /// 塗る四角の数を決める（0 〜 四角の数 に収める）
    /// </summary>
    public void SetFilledCount(int filledCount)
    {
        _filledCount = Mathf.Clamp(filledCount, 0, CellCount);
        Repaint();
    }

    /// <summary>
    /// 0〜1 の割合で塗る（少しでも残っていれば、最低1つは塗る）
    /// </summary>
    public void SetRatio(float ratio)
    {
        // 0.4 × 10 = 4.0000001 のような誤差で 1 つ増えないよう、少しだけ引いてから切り上げる
        int filled = Mathf.CeilToInt(Mathf.Clamp01(ratio) * CellCount - 0.001f);
        SetFilledCount(filled);
    }

    /// <summary>
    /// 塗った四角の色を変える（弾の種類ごとに色を変えたいときなど）
    /// </summary>
    public void SetFilledColor(Color color)
    {
        _filledColor = color;
        Repaint();
    }

    /// <summary>
    /// 四角を count 個、横一列に並べ直す
    /// </summary>
    public void Build(int count)
    {
        count = Mathf.Max(1, count);
        ClearCells();

        if (_backImage != null)
        {
            // 後ろの板は無地の四角にする
            _backImage.sprite = null;
            _backImage.type = Image.Type.Simple;
            _backImage.raycastTarget = false;
        }

        // 板の横幅から、四角1つの幅を決める（板の大きさが 0 のときは仮の幅を使う）
        RectTransform root = (RectTransform)transform;
        float totalWidth = root.rect.width > 1f ? root.rect.width : 100f;
        float cellWidth = (totalWidth - _padding * 2f - _cellGap * (count - 1)) / count;
        cellWidth = Mathf.Max(1f, cellWidth);

        _cells = new Image[count];
        for (int i = 0; i < count; i++)
        {
            GameObject cellObject = new GameObject("Cell" + i, typeof(RectTransform), typeof(Image));
            cellObject.transform.SetParent(transform, false);
            // 板の中に文字などがあっても、四角は一番後ろ（文字の下）に置く
            cellObject.transform.SetSiblingIndex(i);

            // 左端から順に並べる。高さは板の上下の余白を引いた分に合わせる
            RectTransform cellRect = (RectTransform)cellObject.transform;
            cellRect.anchorMin = new Vector2(0f, 0f);
            cellRect.anchorMax = new Vector2(0f, 1f);
            cellRect.pivot = new Vector2(0f, 0.5f);
            cellRect.anchoredPosition = new Vector2(_padding + (cellWidth + _cellGap) * i, 0f);
            cellRect.sizeDelta = new Vector2(cellWidth, -_padding * 2f);

            Image cellImage = cellObject.GetComponent<Image>();
            cellImage.raycastTarget = false;
            _cells[i] = cellImage;
        }

        Repaint();
    }

    /// <summary>四角の数</summary>
    private int CellCount
    {
        get { return _cells == null ? 0 : _cells.Length; }
    }

    /// <summary>
    /// 今ある四角を全部消す
    /// </summary>
    private void ClearCells()
    {
        if (_cells == null)
        {
            return;
        }

        foreach (Image cell in _cells)
        {
            if (cell == null)
            {
                continue;
            }

            // エディターで作り直すときは、その場で消さないと残ってしまう
            if (Application.isPlaying)
            {
                Destroy(cell.gameObject);
            }
            else
            {
                DestroyImmediate(cell.gameObject);
            }
        }

        _cells = new Image[0];
    }

    /// <summary>
    /// 板と四角の色を、今の塗る数に合わせて塗り直す
    /// </summary>
    private void Repaint()
    {
        if (_backImage != null)
        {
            _backImage.color = _backColor;
        }

        for (int i = 0; i < CellCount; i++)
        {
            if (_cells[i] == null)
            {
                continue;
            }

            _cells[i].color = i < _filledCount ? _filledColor : _emptyColor;
        }
    }
}
