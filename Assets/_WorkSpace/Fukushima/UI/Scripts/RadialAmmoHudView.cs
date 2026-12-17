using TMPro;
using UnityEngine;

/// <summary>
/// 左下の「扇状弾丸 UI」。選んだ弾種が手前に回ってきて、大きく・明るく表示される
/// ※配列の並びは AmmoType の順番（0=Seed / 1=Water / 2=Fertilizer）に合わせる
/// </summary>
public class RadialAmmoHudView : MonoBehaviour
{
    /// <summary>弾種の数（Seed / Water / Fertilizer）</summary>
    private const int AmmoTypeCount = 3;

    [Header("弾データ")]
    [Tooltip("種の弾データ（SeedData）")]
    [SerializeField] private AmmoData _seedData;
    [Tooltip("水の弾データ（WaterData）")]
    [SerializeField] private AmmoData _waterData;
    [Tooltip("肥料の弾データ（FertilizerData）")]
    [SerializeField] private AmmoData _fertilizerData;

    [Header("扇の見た目（並び順は Seed / Water / Fertilizer）")]
    [Tooltip("回転させる扇の土台")]
    [SerializeField] private RectTransform _wheelRoot;
    [Tooltip("扇に並べる3つのスロット")]
    [SerializeField] private RectTransform[] _slots = new RectTransform[AmmoTypeCount];
    [Tooltip("スロットの背景（色でハイライトする）")]
    [SerializeField] private UnityEngine.UI.Image[] _slotImages = new UnityEngine.UI.Image[AmmoTypeCount];
    [Tooltip("スロットごとの残弾テキスト")]
    [SerializeField] private TMP_Text[] _slotCountTexts = new TMP_Text[AmmoTypeCount];
    [Tooltip("スロットの色（Seed=黄 / Water=青 / Fertilizer=金緑）")]
    [SerializeField] private Color[] _slotColors = { new Color(1f, 0.85f, 0.2f), new Color(0.2f, 0.6f, 1f), new Color(0.65f, 0.8f, 0.2f) };

    [Header("中央の表示")]
    [Tooltip("選択中の弾の名前を表示するテキスト")]
    [SerializeField] private TMP_Text _selectedNameText;
    [Tooltip("選択中の弾の残弾を表示するテキスト")]
    [SerializeField] private TMP_Text _selectedCountText;
    [Tooltip("リロードゲージ全体（リロード中だけ表示する）")]
    [SerializeField] private GameObject _reloadGaugeRoot;
    [Tooltip("リロードゲージの中身（Image Type = Filled）")]
    [SerializeField] private UnityEngine.UI.Image _reloadGaugeFill;

    [Header("動き")]
    [Tooltip("スロットどうしの角度の間隔（度）")]
    [SerializeField] private float _slotAngleStep = 40f;
    [Tooltip("選択中のスロットが来る角度（度。0=右 / 90=上）")]
    [SerializeField] private float _frontAngle = 45f;
    [Tooltip("扇の中心からスロットまでの距離")]
    [SerializeField] private float _radius = 175f;
    [Tooltip("選択中のスロットが外へ飛び出す距離")]
    [SerializeField] private float _popOutDistance = 30f;
    [Tooltip("選択中のスロットの大きさ")]
    [SerializeField] private float _selectedScale = 1.3f;
    [Tooltip("選択していないスロットの大きさ")]
    [SerializeField] private float _normalScale = 0.85f;
    [Tooltip("回転・拡大のなめらかさ（大きいほど速い）")]
    [SerializeField] private float _animationSpeed = 10f;

    /// <summary>選択中の弾種の番号（0=Seed / 1=Water / 2=Fertilizer）</summary>
    private int _selectedIndex = 0;
    /// <summary>今の扇の角度（度）</summary>
    private float _currentWheelAngle = 0f;
    /// <summary>スロットごとの残弾表示文字列（切替時に中央へ出すため覚えておく）</summary>
    private string[] _countLabels = new string[AmmoTypeCount];

    private void Awake()
    {
        // 最初の残弾表示を弾データから作っておく（イベントが来る前でも表示できるように）
        AmmoData[] datas = { _seedData, _waterData, _fertilizerData };
        for (int i = 0; i < AmmoTypeCount; i++)
        {
            AmmoData data = datas[i];
            if (data == null)
            {
                _countLabels[i] = "-";
            }
            else
            {
                _countLabels[i] = FormatCount(data.magazineSize, data.initialReserveAmmo, data.isInfiniteAmmo, data.isInfiniteReserve);
            }

            if (_slotCountTexts[i] != null)
            {
                _slotCountTexts[i].text = _countLabels[i];
            }
        }

        if (_reloadGaugeRoot != null)
        {
            _reloadGaugeRoot.SetActive(false);
        }

        UpdateCenterTexts();
        // 最初は角度を目標にそろえておく（いきなり回り出さないように）
        _currentWheelAngle = GetTargetWheelAngle();
        ApplySelectionVisuals(1f);
    }

    private void OnEnable()
    {
        GameEvents.OnAmmoSelected += HandleAmmoSelected;
        GameEvents.OnAmmoCountChanged += HandleAmmoCountChanged;
        GameEvents.OnReloadStateChanged += HandleReloadStateChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnAmmoSelected -= HandleAmmoSelected;
        GameEvents.OnAmmoCountChanged -= HandleAmmoCountChanged;
        GameEvents.OnReloadStateChanged -= HandleReloadStateChanged;
    }

    private void Update()
    {
        // 目標の角度・大きさへ少しずつ近づける（0~1 の割合）
        float t = 1f - Mathf.Exp(-_animationSpeed * Time.unscaledDeltaTime);
        ApplySelectionVisuals(t);
    }

    /// <summary>
    /// 弾種が切り替わったときに、選択番号と中央の表示を更新する
    /// </summary>
    private void HandleAmmoSelected(AmmoType selected)
    {
        _selectedIndex = (int)selected;
        // 選択中のスロットを一番手前に描く
        if (_slots[_selectedIndex] != null)
        {
            _slots[_selectedIndex].SetAsLastSibling();
        }

        UpdateCenterTexts();
    }

    /// <summary>
    /// 弾数が変わったときに、その弾種の残弾表示を更新する
    /// </summary>
    private void HandleAmmoCountChanged(AmmoType type, int currentInMag, int reserveAmmo, bool isInfiniteAmmo, bool isInfiniteReserve)
    {
        int index = (int)type;
        _countLabels[index] = FormatCount(currentInMag, reserveAmmo, isInfiniteAmmo, isInfiniteReserve);
        if (_slotCountTexts[index] != null)
        {
            _slotCountTexts[index].text = _countLabels[index];
        }

        UpdateCenterTexts();
    }

    /// <summary>
    /// リロード状態が変わったときに、ゲージの表示・進み具合を更新する
    /// </summary>
    private void HandleReloadStateChanged(AmmoType type, bool isReloading, float progress)
    {
        if (_reloadGaugeRoot != null)
        {
            _reloadGaugeRoot.SetActive(isReloading);
        }

        if (_reloadGaugeFill != null)
        {
            _reloadGaugeFill.fillAmount = Mathf.Clamp01(progress);
        }
    }

    /// <summary>
    /// FPS 2段式の残弾を文字にする（完全無限 → INF / 予備無限 → 10 / INF / 通常 → 10 / 30）
    /// </summary>
    private string FormatCount(int currentInMag, int reserveAmmo, bool isInfiniteAmmo, bool isInfiniteReserve)
    {
        if (isInfiniteAmmo)
        {
            return "INF";
        }

        if (isInfiniteReserve)
        {
            return $"{currentInMag} / INF";
        }

        return $"{currentInMag} / {reserveAmmo}";
    }

    /// <summary>
    /// 中央に選択中の弾の名前と残弾を表示する
    /// </summary>
    private void UpdateCenterTexts()
    {
        if (_selectedNameText != null)
        {
            _selectedNameText.text = GetAmmoName(_selectedIndex);
        }

        if (_selectedCountText != null)
        {
            _selectedCountText.text = _countLabels[_selectedIndex];
        }
    }

    /// <summary>
    /// 弾種の番号から、画面に出す英語の名前を返す
    /// </summary>
    private string GetAmmoName(int index)
    {
        if (index == (int)AmmoType.Seed)
        {
            return "SEED";
        }

        if (index == (int)AmmoType.Water)
        {
            return "WATER";
        }

        return "FERTILIZER";
    }

    /// <summary>
    /// 選択中のスロットが「手前の角度」に来るような扇の角度を返す
    /// </summary>
    private float GetTargetWheelAngle()
    {
        return _frontAngle - _selectedIndex * _slotAngleStep;
    }

    /// <summary>
    /// 扇の回転・スロットの位置・大きさ・色を目標へ近づける（t=1 で一気に合わせる）
    /// </summary>
    private void ApplySelectionVisuals(float t)
    {
        _currentWheelAngle = Mathf.LerpAngle(_currentWheelAngle, GetTargetWheelAngle(), t);
        if (_wheelRoot != null)
        {
            _wheelRoot.localRotation = Quaternion.Euler(0f, 0f, _currentWheelAngle);
        }

        for (int i = 0; i < AmmoTypeCount; i++)
        {
            RectTransform slot = _slots[i];
            if (slot == null)
            {
                continue;
            }

            bool isSelected = i == _selectedIndex;
            // 選択中のスロットだけ少し外側に飛び出させる
            float radius = isSelected ? _radius + _popOutDistance : _radius;
            float angleRad = i * _slotAngleStep * Mathf.Deg2Rad;
            Vector2 targetPos = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)) * radius;
            slot.anchoredPosition = Vector2.Lerp(slot.anchoredPosition, targetPos, t);
            // 扇が回っても文字が傾かないよう、逆向きに回して打ち消す
            slot.localRotation = Quaternion.Euler(0f, 0f, -_currentWheelAngle);
            float targetScale = isSelected ? _selectedScale : _normalScale;
            float scale = Mathf.Lerp(slot.localScale.x, targetScale, t);
            slot.localScale = new Vector3(scale, scale, 1f);
            if (_slotImages[i] != null)
            {
                // 選択中ははっきりした色、それ以外は暗く半透明にする
                Color baseColor = GetSlotColor(i);
                Color targetColor = isSelected ? baseColor : new Color(baseColor.r * 0.5f, baseColor.g * 0.5f, baseColor.b * 0.5f, 0.6f);
                _slotImages[i].color = Color.Lerp(_slotImages[i].color, targetColor, t);
            }
        }
    }

    /// <summary>
    /// スロットの色を返す（色が足りないときは白）
    /// </summary>
    private Color GetSlotColor(int index)
    {
        if (index < _slotColors.Length)
        {
            return _slotColors[index];
        }

        return Color.white;
    }
}
