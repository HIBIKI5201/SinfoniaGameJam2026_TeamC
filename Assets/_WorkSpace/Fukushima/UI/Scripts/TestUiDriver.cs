using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Test_UI シーン専用。キーボードで GameEvents を鳴らして、UI を1画面で確かめるためのドライバ
/// 1/2/3=弾切替 Q=1発撃つ R=リロード H=HP-1 C=収穫 G=周回終了 P=ポーズ T=タイトル表示 Y=リザルト表示
/// </summary>
public class TestUiDriver : MonoBehaviour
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

    [Header("テストの値")]
    [Tooltip("テスト用の最大HP")]
    [SerializeField] private int _maxHp = 5;
    [Tooltip("C キーの収穫でもらえる金額")]
    [SerializeField] private int _harvestReward = 500;
    [Tooltip("最大周回数（GameFlowManager と同じ値にする）")]
    [SerializeField] private int _maxLap = 4;

    [Header("プレビューする画面")]
    [Tooltip("T キーで出し入れするタイトル画面")]
    [SerializeField] private GameObject _titleCanvas;
    [Tooltip("Y キーで出し入れするリザルト画面")]
    [SerializeField] private GameObject _resultCanvas;
    [Tooltip("リザルト画面の ResultView（表示を更新するため）")]
    [SerializeField] private ResultView _resultView;
    [Tooltip("キー操作の説明を出すテキスト（空でもよい）")]
    [SerializeField] private TMP_Text _helpText;

    /// <summary>弾データを番号で取り出すための配列（0=Seed / 1=Water / 2=Fertilizer）</summary>
    private AmmoData[] _ammoDatas;
    /// <summary>弾種ごとのマガジン残弾</summary>
    private int[] _magazine = new int[AmmoTypeCount];
    /// <summary>弾種ごとの予備弾</summary>
    private int[] _reserve = new int[AmmoTypeCount];
    /// <summary>選択中の弾種</summary>
    private AmmoType _selectedAmmo = AmmoType.Seed;
    /// <summary>今の HP</summary>
    private int _currentHp = 0;
    /// <summary>リロード中か</summary>
    private bool _isReloading = false;
    /// <summary>リロード中の弾種（途中で切り替えても、この弾種に弾を入れる）</summary>
    private AmmoType _reloadingAmmo = AmmoType.Seed;
    /// <summary>リロードを始めてからの時間（秒）</summary>
    private float _reloadTimer = 0f;
    /// <summary>今の周回（OnLapChanged で受け取る）</summary>
    private int _currentLap = 1;
    /// <summary>ポーズ画面が開いているか（OnPauseMenuChanged で受け取る）</summary>
    private bool _isPauseShown = false;
    /// <summary>次に Y キーで出すリザルトがクリアか</summary>
    private bool _isNextResultClear = true;

    private void Awake()
    {
        _ammoDatas = new AmmoData[] { _seedData, _waterData, _fertilizerData };
        for (int i = 0; i < AmmoTypeCount; i++)
        {
            if (_ammoDatas[i] != null)
            {
                _magazine[i] = _ammoDatas[i].magazineSize;
                _reserve[i] = _ammoDatas[i].initialReserveAmmo;
            }
        }
    }

    private void OnEnable()
    {
        GameEvents.OnLapChanged += HandleLapChanged;
        GameEvents.OnPauseMenuChanged += HandlePauseMenuChanged;
        GameEvents.OnAmmoRefilled += HandleAmmoRefilled;
    }

    private void OnDisable()
    {
        GameEvents.OnLapChanged -= HandleLapChanged;
        GameEvents.OnPauseMenuChanged -= HandlePauseMenuChanged;
        GameEvents.OnAmmoRefilled -= HandleAmmoRefilled;
    }

    private void Start()
    {
        if (_helpText != null)
        {
            _helpText.text = "TEST KEYS\n1/2/3: SELECT AMMO\nQ: SHOOT  R: RELOAD\nH: DAMAGE  C: HARVEST\nG: LAP END (SHOP)\nP: PAUSE  T: TITLE  Y: RESULT";
        }

        // 最初の状態を UI に送る
        _currentHp = _maxHp;
        GameEvents.RaisePlayerHpChanged(_currentHp, _maxHp);
        for (int i = 0; i < AmmoTypeCount; i++)
        {
            SendAmmoCount((AmmoType)i);
        }

        GameEvents.RaiseAmmoSelected(_selectedAmmo);
    }

    private void Update()
    {
        UpdateReload();
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.digit1Key.wasPressedThisFrame)
        {
            SelectAmmo(AmmoType.Seed);
        }

        if (keyboard.digit2Key.wasPressedThisFrame)
        {
            SelectAmmo(AmmoType.Water);
        }

        if (keyboard.digit3Key.wasPressedThisFrame)
        {
            SelectAmmo(AmmoType.Fertilizer);
        }

        if (keyboard.qKey.wasPressedThisFrame)
        {
            Shoot();
        }

        if (keyboard.rKey.wasPressedThisFrame)
        {
            StartReload();
        }

        if (keyboard.hKey.wasPressedThisFrame)
        {
            Damage();
        }

        if (keyboard.cKey.wasPressedThisFrame)
        {
            Harvest();
        }

        if (keyboard.gKey.wasPressedThisFrame)
        {
            FinishLap();
        }

        if (keyboard.pKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        if (keyboard.tKey.wasPressedThisFrame)
        {
            ToggleTitle();
        }

        if (keyboard.yKey.wasPressedThisFrame)
        {
            ToggleResult();
        }
    }

    /// <summary>弾を切り替える</summary>
    public void SelectAmmo(AmmoType type)
    {
        _selectedAmmo = type;
        GameEvents.RaiseAmmoSelected(type);
    }

    /// <summary>選択中の弾を1発撃ったことにする</summary>
    public void Shoot()
    {
        int index = (int)_selectedAmmo;
        AmmoData data = _ammoDatas[index];
        // 完全無限の弾は減らない。マガジンが空なら撃てない
        if (data != null && !data.isInfiniteAmmo && _magazine[index] > 0 && !_isReloading)
        {
            _magazine[index]--;
        }

        SendAmmoCount(_selectedAmmo);
    }

    /// <summary>選択中の弾のリロードを始める</summary>
    public void StartReload()
    {
        AmmoData data = _ammoDatas[(int)_selectedAmmo];
        if (_isReloading || data == null || data.isInfiniteAmmo)
        {
            return;
        }

        _isReloading = true;
        _reloadingAmmo = _selectedAmmo;
        _reloadTimer = 0f;
        GameEvents.RaiseReloadStateChanged(_reloadingAmmo, true, 0f);
    }

    /// <summary>HP を1減らす（0 の次は満タンに戻す。OnPlayerDead は出さない）</summary>
    public void Damage()
    {
        _currentHp--;
        if (_currentHp < 0)
        {
            _currentHp = _maxHp;
        }

        GameEvents.RaisePlayerHpChanged(_currentHp, _maxHp);
    }

    /// <summary>画面の中のランダムな位置で収穫が起きたことにする</summary>
    public void Harvest()
    {
        Vector3 worldPos = Vector3.zero;
        Camera cam = Camera.main;
        if (cam != null)
        {
            // 画面の真ん中あたりのランダムな位置をワールド座標にする
            Vector3 screenPos = new Vector3(Screen.width * Random.Range(0.35f, 0.65f), Screen.height * Random.Range(0.4f, 0.6f), 10f);
            worldPos = cam.ScreenToWorldPoint(screenPos);
        }

        GameEvents.RaiseCropHarvested(_harvestReward, worldPos);
    }

    /// <summary>ゴールに着いたことにする（GameFlowManager が周回リザルトを出す）</summary>
    public void FinishLap()
    {
        // 最後の周でゴールすると本番の ResultScene へ移動してしまうので、テストでは止める
        if (_currentLap >= _maxLap)
        {
            Debug.Log("[TestUiDriver] 最終周のため G は無効です（ResultScene へ移動しないように）");
            return;
        }

        GameEvents.RaiseLapGoalReached();
    }

    /// <summary>ポーズ画面を開く / 閉じる</summary>
    public void TogglePause()
    {
        GameEvents.RaisePauseMenuChanged(!_isPauseShown);
    }

    /// <summary>タイトル画面を出す / 隠す</summary>
    public void ToggleTitle()
    {
        if (_titleCanvas != null)
        {
            _titleCanvas.SetActive(!_titleCanvas.activeSelf);
        }
    }

    /// <summary>リザルト画面を出す / 隠す（出すたびにクリアとゲームオーバーを交互にする）</summary>
    public void ToggleResult()
    {
        if (_resultCanvas == null)
        {
            return;
        }

        if (_resultCanvas.activeSelf)
        {
            _resultCanvas.SetActive(false);
            return;
        }

        GameResultData.SetResult(12345, _isNextResultClear, _currentLap);
        _isNextResultClear = !_isNextResultClear;
        _resultCanvas.SetActive(true);
        if (_resultView != null)
        {
            _resultView.ShowResult();
        }
    }

    /// <summary>
    /// リロード中なら進み具合を送り、終わったらマガジンに弾を入れる
    /// </summary>
    private void UpdateReload()
    {
        if (!_isReloading)
        {
            return;
        }

        int index = (int)_reloadingAmmo;
        AmmoData data = _ammoDatas[index];
        _reloadTimer += Time.deltaTime;
        float reloadSeconds = data.reloadSeconds;
        float progress = reloadSeconds > 0f ? _reloadTimer / reloadSeconds : 1f;
        if (progress < 1f)
        {
            GameEvents.RaiseReloadStateChanged(_reloadingAmmo, true, progress);
            return;
        }

        // リロード完了：足りない分を予備から入れる（予備無限ならそのまま満タン）
        int need = data.magazineSize - _magazine[index];
        int amount = data.isInfiniteReserve ? need : Mathf.Min(need, _reserve[index]);
        _magazine[index] += amount;
        if (!data.isInfiniteReserve)
        {
            _reserve[index] -= amount;
        }

        _isReloading = false;
        GameEvents.RaiseReloadStateChanged(_reloadingAmmo, false, 1f);
        SendAmmoCount(_reloadingAmmo);
    }

    /// <summary>
    /// 指定した弾種の残弾を UI に送る
    /// </summary>
    private void SendAmmoCount(AmmoType type)
    {
        int index = (int)type;
        AmmoData data = _ammoDatas[index];
        bool isInfiniteAmmo = data != null && data.isInfiniteAmmo;
        bool isInfiniteReserve = data != null && data.isInfiniteReserve;
        GameEvents.RaiseAmmoCountChanged(type, _magazine[index], _reserve[index], isInfiniteAmmo, isInfiniteReserve);
    }

    private void HandleLapChanged(int currentLap, int maxLap)
    {
        _currentLap = currentLap;
        _maxLap = maxLap;
    }

    private void HandlePauseMenuChanged(bool isPaused)
    {
        _isPauseShown = isPaused;
    }

    /// <summary>
    /// ショップで弾を買ったら予備弾を増やす
    /// </summary>
    private void HandleAmmoRefilled(AmmoType type, int amount)
    {
        int index = (int)type;
        _reserve[index] += amount;
        AmmoData data = _ammoDatas[index];
        if (data != null && !data.isInfiniteReserve)
        {
            _reserve[index] = Mathf.Min(_reserve[index], data.maxReserveAmmo);
        }

        SendAmmoCount(type);
    }
}
