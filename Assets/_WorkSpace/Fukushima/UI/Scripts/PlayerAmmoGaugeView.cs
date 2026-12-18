using TMPro;
using UnityEngine;

/// <summary>
/// プレイヤーの頭の上に、装備中の弾の残弾ゲージと数字を出すクラス（左下の扇まで目を動かさなくて済むように）
/// ・種、肥料：最大所持数に対する残りの割合でバーを伸ばし、「30 / 50」（残り / 最大）と出す
/// ・水（無限弾）：バーを満タンにして「∞」と出す
/// ※Screen Space - Overlay の Canvas の中に置く。ショップ中・ポーズ中・プレイヤーがいないときは隠す
/// </summary>
public class PlayerAmmoGaugeView : MonoBehaviour
{
    [Header("表示する部品")]
    [Tooltip("出し入れするゲージ全体")]
    [SerializeField] private RectTransform _gaugeRoot;
    [Tooltip("残弾の区切りゲージ（四角を並べて塗る）")]
    [SerializeField] private SegmentGaugeView _gauge;
    [Tooltip("残弾の数字（「30 / 50」「∞」）")]
    [SerializeField] private TMP_Text _countText;

    [Header("追いかける相手")]
    [Tooltip("プレイヤー（空なら PlayerAutoRunner を自動で探す）")]
    [SerializeField] private Transform _target;
    [Tooltip("ワールド座標を画面座標に変えるカメラ（空なら Main Camera）")]
    [SerializeField] private Camera _worldCamera;
    [Tooltip("プレイヤーの位置から、どれだけずらした所に出すか（ワールドの長さ）")]
    [SerializeField] private Vector3 _worldOffset = new Vector3(0f, 1.35f, 0f);
    [Tooltip("追いかける速さ（大きいほどピタッと付いてくる）")]
    [SerializeField] private float _followSpeed = 20f;

    [Header("弾の色（Seed / Water / Fertilizer の順）")]
    [Tooltip("弾種ごとのバーの色")]
    [SerializeField] private Color[] _ammoColors =
    {
        new Color(0.961f, 0.722f, 0.180f), // 種 #F5B82E
        new Color(0.161f, 0.659f, 0.949f), // 水 #29A8F2
        new Color(0.424f, 0.769f, 0.231f)  // 肥料 #6CC43B
    };
    [Tooltip("ゲージの四角の最大数（最大所持数が大きいときはこの数で区切る）")]
    [SerializeField] private int _maxCellCount = 10;
    [Tooltip("無限弾のときの「∞」の文字の大きさ")]
    [SerializeField] private float _infinityFontSize = 34f;
    [Tooltip("残弾の数字の文字の大きさ")]
    [SerializeField] private float _countFontSize = 22f;

    /// <summary>弾種ごとの残り弾数（Seed / Water / Fertilizer）</summary>
    private int[] _currentAmmo = new int[3];
    /// <summary>弾種ごとの最大所持数</summary>
    private int[] _maxAmmo = new int[3];
    /// <summary>弾種ごとの、無限弾かどうか</summary>
    private bool[] _isInfinite = new bool[3];
    /// <summary>装備中の弾種</summary>
    private AmmoType _selected = AmmoType.Seed;
    /// <summary>ショップ中か</summary>
    private bool _isInShop = false;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;
    /// <summary>最初の1回は、追いかけずにその場所へ置く</summary>
    private bool _hasPlaced = false;

    private void OnEnable()
    {
        GameEvents.OnAmmoSelected += HandleAmmoSelected;
        GameEvents.OnAmmoCountChanged += HandleAmmoCountChanged;
        GameEvents.OnLapSummaryReady += HandleLapSummaryReady;
        GameEvents.OnLapChanged += HandleLapChanged;
        GameEvents.OnPauseMenuChanged += HandlePauseMenuChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnAmmoSelected -= HandleAmmoSelected;
        GameEvents.OnAmmoCountChanged -= HandleAmmoCountChanged;
        GameEvents.OnLapSummaryReady -= HandleLapSummaryReady;
        GameEvents.OnLapChanged -= HandleLapChanged;
        GameEvents.OnPauseMenuChanged -= HandlePauseMenuChanged;
    }

    private void Start()
    {
        FindTargetAndCamera();
        Refresh();
    }

    /// <summary>
    /// プレイヤーとカメラを探す（まだ持っていないときだけ）
    /// </summary>
    private void FindTargetAndCamera()
    {
        if (_target == null)
        {
            PlayerAutoRunner player = FindFirstObjectByType<PlayerAutoRunner>();
            if (player != null)
            {
                _target = player.transform;
            }
        }

        if (_worldCamera == null || _worldCamera.gameObject.scene != gameObject.scene)
        {
            _worldCamera = null;
            foreach (Camera cam in FindObjectsByType<Camera>(FindObjectsSortMode.None))
            {
                if (cam != null && cam.gameObject.scene == gameObject.scene)
                {
                    _worldCamera = cam;
                    break;
                }
            }

            if (_worldCamera == null)
            {
                _worldCamera = Camera.main;
            }

            _hasPlaced = false;
        }
    }

    private void LateUpdate()
    {
        FindTargetAndCamera();

        // ショップ中・ポーズ中・プレイヤーがいないときは隠す
        bool isVisible = _target != null && _worldCamera != null && !_isInShop && !_isPaused;
        if (_gaugeRoot.gameObject.activeSelf != isVisible)
        {
            _gaugeRoot.gameObject.SetActive(isVisible);
        }

        if (!isVisible) return;

        // プレイヤーの頭の上の位置を、画面のピクセル座標に変える（Overlay の Canvas はそのまま position に入れられる）
        Vector3 screenPos = _worldCamera.WorldToScreenPoint(_target.position + _worldOffset);
        screenPos.z = 0f;
        if (!_hasPlaced)
        {
            _gaugeRoot.position = screenPos;
            _hasPlaced = true;
        }
        else
        {
            // なめらかに追いかける
            _gaugeRoot.position = Vector3.Lerp(_gaugeRoot.position, screenPos, _followSpeed * Time.deltaTime);
        }
    }

    private void HandleAmmoSelected(AmmoType selected)
    {
        _selected = selected;
        Refresh();
    }

    private void HandleAmmoCountChanged(AmmoType type, int currentAmmo, int maxAmmo, bool isInfiniteAmmo, bool isInfiniteReserve)
    {
        int index = (int)type;
        _currentAmmo[index] = currentAmmo;
        _maxAmmo[index] = maxAmmo;
        _isInfinite[index] = isInfiniteAmmo;
        Refresh();
    }

    private void HandleLapSummaryReady(int lap, int escapedPests, int damagedPlots)
    {
        _isInShop = true;
    }

    private void HandleLapChanged(int currentLap, int maxLap)
    {
        // 次の周が始まったら、また表示する
        _isInShop = false;
        _hasPlaced = false;
    }

    private void HandlePauseMenuChanged(bool isPaused)
    {
        _isPaused = isPaused;
    }

    /// <summary>
    /// 装備中の弾に合わせて、バーの長さ・色と文字を更新する
    /// </summary>
    private void Refresh()
    {
        int index = (int)_selected;
        float ratio;
        int cellCount = _maxCellCount;
        if (_isInfinite[index])
        {
            ratio = 1f;
            SetText("∞", _infinityFontSize);
        }
        else
        {
            ratio = _maxAmmo[index] > 0 ? (float)_currentAmmo[index] / _maxAmmo[index] : 0f;
            // 最大所持数が小さいときは 1 発 = 1 つの四角にする（大きいときは最大数にまとめる）
            cellCount = Mathf.Clamp(_maxAmmo[index], 1, _maxCellCount);
            SetText(_currentAmmo[index] + " / " + _maxAmmo[index], _countFontSize);
        }

        if (_gauge != null)
        {
            _gauge.SetCellCount(cellCount);
            if (index < _ammoColors.Length)
            {
                _gauge.SetFilledColor(_ammoColors[index]);
            }

            // 割合の分だけ左から塗る（0 = 空、1 = 満タン）
            _gauge.SetRatio(ratio);
        }
    }

    private void SetText(string text, float fontSize)
    {
        if (_countText == null) return;
        _countText.text = text;
        _countText.fontSize = fontSize;
    }
}
