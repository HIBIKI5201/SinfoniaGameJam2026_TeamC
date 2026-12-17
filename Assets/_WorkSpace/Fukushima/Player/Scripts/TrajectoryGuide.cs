using SymphonyFramework.FermataModule;
using UnityEngine;

/// <summary>
/// 弾がどう飛ぶかを、小さな点の列で先に見せる予測ガイド
/// 位置の式：p(t) = p0 + v0 × t + 1/2 × g × t²
/// （p0 = 銃口の位置、v0 = 初速、g = 重力 × 弾の重力倍率）
/// </summary>
public class TrajectoryGuide : MonoBehaviour, IGameplayPausable
{
    [Header("参照")]
    [Tooltip("弾の初速・重力倍率・色を持つ ParabolicShooter")]
    [SerializeField] private ParabolicShooter _shooter;
    [Tooltip("銃の向きと銃口を持つ GunAimController")]
    [SerializeField] private GunAimController _gunAim;

    [Header("点の見た目")]
    [Tooltip("点に使う丸いスプライト")]
    [SerializeField] private Sprite _dotSprite;
    [Tooltip("点の数")]
    [SerializeField] private int _dotCount = 18;
    [Tooltip("点と点の時間の間隔（秒）")]
    [SerializeField] private float _timeStep = 0.06f;
    [Tooltip("点の大きさ")]
    [SerializeField] private float _dotScale = 0.6f;
    [Tooltip("点の描画順（大きいほど手前）")]
    [SerializeField] private int _sortingOrder = 20;
    [Tooltip("点のまわりに付ける黒いふちの大きさ（点の何倍か。1 以下ならふちを付けない）")]
    [SerializeField] private float _outlineScale = 1.6f;
    [Tooltip("地面の上面の高さ。これより下に来た点は隠す（地面の中に点が描かれないようにする）")]
    [SerializeField] private float _groundY = -0.5f;

    /// <summary>作った点（毎フレーム位置だけ動かして使い回す）</summary>
    private SpriteRenderer[] _dots;
    /// <summary>点の後ろに置く黒いふち（明るい背景でも点が見えるようにする。無いときは null）</summary>
    private SpriteRenderer[] _outlines;
    /// <summary>今の点の色</summary>
    private Color _dotColor = Color.white;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;

    /// <summary>点と点の時間の間隔（秒）</summary>
    public float TimeStep => _timeStep;

    private void Awake()
    {
        // 点を最初に全部作っておく（毎フレーム作ったり消したりしない）
        _dots = new SpriteRenderer[_dotCount];
        _outlines = new SpriteRenderer[_dotCount];
        for (int i = 0; i < _dotCount; i++)
        {
            GameObject dot = new GameObject($"Dot_{i:00}");
            dot.transform.SetParent(transform, false);
            dot.transform.localScale = Vector3.one * _dotScale;
            SpriteRenderer dotRenderer = dot.AddComponent<SpriteRenderer>();
            dotRenderer.sprite = _dotSprite;
            dotRenderer.sortingOrder = _sortingOrder;
            _dots[i] = dotRenderer;
            if (_outlineScale > 1f)
            {
                // 点の子に、ひと回り大きい黒い点を点の後ろ（描画順 -1）に置いてふちにする
                GameObject outline = new GameObject("Outline");
                outline.transform.SetParent(dot.transform, false);
                outline.transform.localScale = Vector3.one * _outlineScale;
                SpriteRenderer outlineRenderer = outline.AddComponent<SpriteRenderer>();
                outlineRenderer.sprite = _dotSprite;
                outlineRenderer.sortingOrder = _sortingOrder - 1;
                outlineRenderer.color = Color.black;
                _outlines[i] = outlineRenderer;
            }
        }
    }

    private void OnEnable()
    {
        GameEvents.OnAmmoSelected += HandleAmmoSelected;
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        GameEvents.OnAmmoSelected -= HandleAmmoSelected;
        Fermata.Unregister(this);
    }

    private void LateUpdate()
    {
        // 銃が回り終わったあと（LateUpdate）に点を並べる
        if (_isPaused || _shooter == null || _gunAim == null || _gunAim.MuzzlePoint == null) return;
        for (int i = 0; i < _dots.Length; i++)
        {
            float t = (i + 1) * _timeStep;
            Vector3 point = GetPointAt(t);
            _dots[i].transform.position = point;
            // 地面より下に来た点は隠す（地面より上なら見せる）
            bool isAboveGround = point.y >= _groundY;
            _dots[i].enabled = isAboveGround;
            if (_outlines[i] != null)
            {
                _outlines[i].enabled = isAboveGround;
            }

            // 先の点ほど少し薄くする
            Color color = _dotColor;
            color.a = Mathf.Lerp(0.9f, 0.3f, (float)i / _dots.Length);
            _dots[i].color = color;
            if (_outlines[i] != null)
            {
                // ふちも点と同じだけ薄くする
                _outlines[i].color = new Color(0f, 0f, 0f, color.a);
            }
        }
    }

    /// <summary>
    /// 発射して t 秒後に弾がいるはずの位置を返す
    /// </summary>
    public Vector3 GetPointAt(float t)
    {
        Vector2 p0 = _gunAim.MuzzlePoint.position;
        Vector2 v0 = _gunAim.AimDirection * _shooter.LaunchSpeed;
        Vector2 g = Physics2D.gravity * _shooter.BulletGravityScale;
        Vector2 p = p0 + v0 * t + 0.5f * g * t * t;
        return new Vector3(p.x, p.y, 0f);
    }

    public void Pause()
    {
        _isPaused = true;
        SetDotsVisible(false);
    }

    public void Resume()
    {
        _isPaused = false;
        SetDotsVisible(true);
    }

    /// <summary>
    /// 弾種が変わったら点の色を弾の色に合わせる
    /// </summary>
    private void HandleAmmoSelected(AmmoType ammoType)
    {
        if (_shooter != null)
        {
            _dotColor = _shooter.GetAmmoColor(ammoType);
        }
    }

    /// <summary>
    /// 点をまとめて表示 / 非表示にする
    /// </summary>
    private void SetDotsVisible(bool isVisible)
    {
        foreach (SpriteRenderer dot in _dots)
        {
            dot.enabled = isVisible;
        }

        foreach (SpriteRenderer outline in _outlines)
        {
            if (outline != null)
            {
                outline.enabled = isVisible;
            }
        }
    }
}
