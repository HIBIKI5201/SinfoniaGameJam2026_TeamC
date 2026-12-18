using SymphonyFramework.FermataModule;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 3種類の弾（種・水・肥料）の残弾・切り替え・リロードを管理するクラス（FPS のような「マガジン＋予備弾」式）
/// ※配列の並びは AmmoType の順番（0=Seed / 1=Water / 2=Fertilizer）
/// </summary>
public class AmmoController : MonoBehaviour, IGameplayPausable
{
    /// <summary>弾種の数（Seed / Water / Fertilizer）</summary>
    private const int AmmoTypeCount = 3;

    [Header("入力")]
    [Tooltip("プレイヤーの入力（PlayerInputActions）。SwitchAmmo_Next / SwitchAmmo_Scroll / SwitchAmmo_Select / Reload を使う")]
    [SerializeField] private InputActionAsset _inputActions;

    [Header("弾データ")]
    [Tooltip("種の弾データ（SeedData）")]
    [SerializeField] private AmmoData _seedData;
    [Tooltip("水の弾データ（WaterData）")]
    [SerializeField] private AmmoData _waterData;
    [Tooltip("肥料の弾データ（FertilizerData）")]
    [SerializeField] private AmmoData _fertilizerData;

    private InputAction _nextAction;
    private InputAction _scrollAction;
    private InputAction _selectAction;
    private InputAction _reloadAction;
    /// <summary>弾データを番号で取り出すための配列</summary>
    private AmmoData[] _ammoDatas;
    /// <summary>弾種ごとのマガジンの大きさ（ショップの強化で増える。弾データ本体は書き換えない）</summary>
    private int[] _magazineCapacity = new int[AmmoTypeCount];
    /// <summary>弾種ごとのマガジン残弾</summary>
    private int[] _magazine = new int[AmmoTypeCount];
    /// <summary>弾種ごとの予備弾</summary>
    private int[] _reserve = new int[AmmoTypeCount];
    /// <summary>選択中の弾種</summary>
    private AmmoType _selectedAmmo = AmmoType.Seed;
    /// <summary>次の1発を撃てるまでの残り時間（秒）</summary>
    private float _cooldownTimer = 0f;
    /// <summary>リロード中か</summary>
    private bool _isReloading = false;
    /// <summary>リロードを始めてからの時間（秒）</summary>
    private float _reloadTimer = 0f;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;

    /// <summary>選択中の弾種</summary>
    public AmmoType SelectedAmmo => _selectedAmmo;
    /// <summary>リロード中か</summary>
    public bool IsReloading => _isReloading;

    private void Awake()
    {
        _ammoDatas = new AmmoData[] { _seedData, _waterData, _fertilizerData };
        // マガジンは満タン、予備は「最初に持っている数」から始める
        for (int i = 0; i < AmmoTypeCount; i++)
        {
            AmmoData data = _ammoDatas[i];
            if (data == null || data.isInfiniteAmmo)
            {
                continue;
            }

            _magazineCapacity[i] = data.magazineSize;
            _magazine[i] = _magazineCapacity[i];
            _reserve[i] = data.initialReserveAmmo;
        }

        if (_inputActions != null)
        {
            _nextAction = _inputActions.FindAction("Player/SwitchAmmo_Next");
            _scrollAction = _inputActions.FindAction("Player/SwitchAmmo_Scroll");
            _selectAction = _inputActions.FindAction("Player/SwitchAmmo_Select");
            _reloadAction = _inputActions.FindAction("Player/Reload");
        }
    }

    private void OnEnable()
    {
        if (_nextAction != null) _nextAction.Enable();
        if (_scrollAction != null) _scrollAction.Enable();
        if (_reloadAction != null) _reloadAction.Enable();
        if (_selectAction != null)
        {
            _selectAction.performed += HandleSelectPerformed;
            _selectAction.Enable();
        }

        GameEvents.OnAmmoRefilled += HandleAmmoRefilled;
        Fermata.Register(this);
    }

    private void OnDisable()
    {
        if (_nextAction != null) _nextAction.Disable();
        if (_scrollAction != null) _scrollAction.Disable();
        if (_reloadAction != null) _reloadAction.Disable();
        if (_selectAction != null)
        {
            _selectAction.performed -= HandleSelectPerformed;
            _selectAction.Disable();
        }

        GameEvents.OnAmmoRefilled -= HandleAmmoRefilled;
        Fermata.Unregister(this);
    }

    private void Start()
    {
        // HUD が最初から正しい表示になるよう、3種類すべての残弾と選択中の弾を知らせる
        for (int i = 0; i < AmmoTypeCount; i++)
        {
            RaiseCount((AmmoType)i);
        }

        GameEvents.RaiseAmmoSelected(_selectedAmmo);
    }

    private void Update()
    {
        if (_isPaused) return;
        ReadSwitchInput();
        // 次の1発までの待ち時間を減らす
        if (_cooldownTimer > 0f)
        {
            _cooldownTimer -= Time.deltaTime;
        }

        if (_isReloading)
        {
            UpdateReload();
        }
    }

    /// <summary>
    /// 弾種を切り替える（リロード中なら中止する）
    /// </summary>
    public void SelectAmmo(AmmoType ammoType)
    {
        if (_isPaused || ammoType == _selectedAmmo) return;
        CancelReload();
        _selectedAmmo = ammoType;
        GameEvents.RaiseAmmoSelected(_selectedAmmo);
    }

    /// <summary>
    /// 弾種を順番に切り替える（direction = +1 で次、-1 で前。Seed → Water → Fertilizer → Seed）
    /// </summary>
    public void CycleAmmo(int direction)
    {
        int index = (int)_selectedAmmo + direction;
        // 0〜2 の範囲をはみ出したら反対側へ回す
        if (index >= AmmoTypeCount) index = 0;
        if (index < 0) index = AmmoTypeCount - 1;
        SelectAmmo((AmmoType)index);
    }

    /// <summary>
    /// 選択中の弾をリロードする（マガジン満タン・予備0・無限弾のときは何もしない）
    /// </summary>
    public void StartReload()
    {
        if (_isPaused || _isReloading) return;
        int index = (int)_selectedAmmo;
        AmmoData data = _ammoDatas[index];
        if (data == null || data.isInfiniteAmmo) return;            // 無限弾はリロード不要
        if (_magazine[index] >= _magazineCapacity[index]) return;    // もう満タン
        if (!data.isInfiniteReserve && _reserve[index] <= 0) return; // 予備が無い
        _isReloading = true;
        _reloadTimer = 0f;
        GameEvents.RaiseReloadStateChanged(_selectedAmmo, true, 0f);
    }

    /// <summary>
    /// 1発撃てるなら弾を1つ減らして true を返す（撃てなければ false）
    /// </summary>
    public bool TryConsumeForShot(out AmmoType ammoType)
    {
        ammoType = _selectedAmmo;
        if (_isPaused || _isReloading || _cooldownTimer > 0f) return false;
        int index = (int)_selectedAmmo;
        AmmoData data = _ammoDatas[index];
        if (data == null) return false;
        // 無限弾は数を減らさない
        if (!data.isInfiniteAmmo)
        {
            if (_magazine[index] <= 0)
            {
                // 弾切れなら自動でリロードを始める（予備が無ければ何も起きない）
                StartReload();
                return false;
            }

            _magazine[index]--;
            RaiseCount(_selectedAmmo);
        }

        _cooldownTimer = data.cooldownSeconds;
        return true;
    }

    /// <summary>
    /// 弾種ごとのマガジン残弾を返す（テスト・表示用）
    /// </summary>
    public int GetMagazine(AmmoType ammoType)
    {
        return _magazine[(int)ammoType];
    }

    /// <summary>
    /// 弾種ごとの予備弾を返す（テスト・表示用）
    /// </summary>
    public int GetReserve(AmmoType ammoType)
    {
        return _reserve[(int)ammoType];
    }

    /// <summary>
    /// 弾種ごとのマガジンの大きさ（強化後の数）を返す（ゲージの表示用）
    /// </summary>
    public int GetMagazineCapacity(AmmoType ammoType)
    {
        return _magazineCapacity[(int)ammoType];
    }

    /// <summary>
    /// マガジンの大きさを addAmount 発ぶん増やし、増えた分をすぐマガジンにも入れる（ショップの強化）
    /// ※無限弾の弾種や、0 以下の増加量のときは何もしない
    /// </summary>
    public void UpgradeMagazine(AmmoType ammoType, int addAmount)
    {
        int index = (int)ammoType;
        AmmoData data = _ammoDatas[index];
        if (data == null || data.isInfiniteAmmo || addAmount <= 0) return;
        _magazineCapacity[index] += addAmount;
        _magazine[index] += addAmount;
        // HUD などへ新しい残弾を知らせる
        RaiseCount(ammoType);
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
    /// 右クリック・ホイールで弾種を切り替える（1/2/3 キーは HandleSelectPerformed で受け取る）
    /// </summary>
    private void ReadSwitchInput()
    {
        if (_nextAction != null && _nextAction.WasPressedThisFrame())
        {
            CycleAmmo(1);
        }

        if (_scrollAction != null)
        {
            // ホイールを上に回すと前の弾、下に回すと次の弾
            float scroll = _scrollAction.ReadValue<float>();
            if (scroll > 0f)
            {
                CycleAmmo(-1);
            }
            else if (scroll < 0f)
            {
                CycleAmmo(1);
            }
        }

        if (_reloadAction != null && _reloadAction.WasPressedThisFrame())
        {
            StartReload();
        }
    }

    /// <summary>
    /// 1/2/3 キーが押されたら、押したキーの名前で弾種を選ぶ
    /// </summary>
    private void HandleSelectPerformed(InputAction.CallbackContext context)
    {
        string keyName = context.control.name;
        if (keyName == "1")
        {
            SelectAmmo(AmmoType.Seed);
        }
        else if (keyName == "2")
        {
            SelectAmmo(AmmoType.Water);
        }
        else if (keyName == "3")
        {
            SelectAmmo(AmmoType.Fertilizer);
        }
    }

    /// <summary>
    /// リロードを進め、時間がたったら予備弾からマガジンへ弾を移す
    /// </summary>
    private void UpdateReload()
    {
        int index = (int)_selectedAmmo;
        AmmoData data = _ammoDatas[index];
        _reloadTimer += Time.deltaTime;
        float progress = data.reloadSeconds > 0f ? _reloadTimer / data.reloadSeconds : 1f;
        if (progress < 1f)
        {
            GameEvents.RaiseReloadStateChanged(_selectedAmmo, true, progress);
            return;
        }

        // 足りない分だけ予備から移す（予備が少なければ、あるだけ）
        int need = _magazineCapacity[index] - _magazine[index];
        int amount = data.isInfiniteReserve ? need : Mathf.Min(need, _reserve[index]);
        _magazine[index] += amount;
        if (!data.isInfiniteReserve)
        {
            _reserve[index] -= amount;
        }

        _isReloading = false;
        GameEvents.RaiseReloadStateChanged(_selectedAmmo, false, 1f);
        RaiseCount(_selectedAmmo);
    }

    /// <summary>
    /// リロードを途中でやめる（弾種を切り替えたとき）
    /// </summary>
    private void CancelReload()
    {
        if (!_isReloading) return;
        _isReloading = false;
        GameEvents.RaiseReloadStateChanged(_selectedAmmo, false, 0f);
    }

    /// <summary>
    /// 弾をもらったら（ショップで買った・害獣を倒した）、まずマガジンの空きへ直接入れ、
    /// あふれた分を予備弾へ入れる（予備は最大数まで）。リロード待ちなしですぐ撃てるようにするため
    /// ※その弾をリロード中のときは、リロードとぶつからないよう全部予備へ入れる
    /// </summary>
    private void HandleAmmoRefilled(AmmoType ammoType, int amount)
    {
        int index = (int)ammoType;
        AmmoData data = _ammoDatas[index];
        if (data == null || data.isInfiniteAmmo || data.isInfiniteReserve) return;
        bool isReloadingThis = _isReloading && ammoType == _selectedAmmo;
        if (!isReloadingThis)
        {
            int space = _magazineCapacity[index] - _magazine[index];
            int toMagazine = Mathf.Clamp(amount, 0, space);
            _magazine[index] += toMagazine;
            amount -= toMagazine;
        }

        _reserve[index] = Mathf.Min(_reserve[index] + amount, data.maxReserveAmmo);
        RaiseCount(ammoType);
    }

    /// <summary>
    /// 指定した弾種の残弾を HUD などへ知らせる
    /// </summary>
    private void RaiseCount(AmmoType ammoType)
    {
        int index = (int)ammoType;
        AmmoData data = _ammoDatas[index];
        if (data == null) return;
        GameEvents.RaiseAmmoCountChanged(ammoType, _magazine[index], _reserve[index], data.isInfiniteAmmo, data.isInfiniteReserve);
    }
}
