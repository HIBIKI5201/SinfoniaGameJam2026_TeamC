using SymphonyFramework.FermataModule;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// 3種類の弾（種・水・肥料）の「残り弾数 / 最大所持数」と弾種切替を管理するクラス（リロードなし）
/// ※配列の並びは AmmoType の順番（0=Seed / 1=Water / 2=Fertilizer）
/// </summary>
public class AmmoController : MonoBehaviour, IGameplayPausable
{
    /// <summary>弾種の数（Seed / Water / Fertilizer）</summary>
    private const int AmmoTypeCount = 3;

    [Header("入力")]
    [Tooltip("プレイヤーの入力（PlayerInputActions）。SwitchAmmo_Next / SwitchAmmo_Scroll / SwitchAmmo_Select を使う")]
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
    /// <summary>弾データを番号で取り出すための配列</summary>
    private AmmoData[] _ammoDatas;
    /// <summary>弾種ごとの最大所持数（ショップの拡張で増える。弾データ本体は書き換えない）</summary>
    private int[] _maxAmmo = new int[AmmoTypeCount];
    /// <summary>弾種ごとの残り弾数</summary>
    private int[] _currentAmmo = new int[AmmoTypeCount];
    /// <summary>選択中の弾種</summary>
    private AmmoType _selectedAmmo = AmmoType.Seed;
    /// <summary>次の1発を撃てるまでの残り時間（秒）</summary>
    private float _cooldownTimer = 0f;
    /// <summary>ポーズ中か</summary>
    private bool _isPaused = false;

    /// <summary>選択中の弾種</summary>
    public AmmoType SelectedAmmo => _selectedAmmo;
    /// <summary>リロードは廃止したため常に false</summary>
    public bool IsReloading => false;

    private void Awake()
    {
        _ammoDatas = new AmmoData[] { _seedData, _waterData, _fertilizerData };
        // 最大所持数は弾データの初期値（magazineSize）から始め、残弾は満タンでスタートする
        for (int i = 0; i < AmmoTypeCount; i++)
        {
            AmmoData data = _ammoDatas[i];
            if (data == null || data.isInfiniteAmmo)
            {
                continue;
            }

            _maxAmmo[i] = data.magazineSize;
            _currentAmmo[i] = _maxAmmo[i];
        }

        if (_inputActions != null)
        {
            _nextAction = _inputActions.FindAction("Player/SwitchAmmo_Next");
            _scrollAction = _inputActions.FindAction("Player/SwitchAmmo_Scroll");
            _selectAction = _inputActions.FindAction("Player/SwitchAmmo_Select");
        }
    }

    private void OnEnable()
    {
        if (_nextAction != null) _nextAction.Enable();
        if (_scrollAction != null) _scrollAction.Enable();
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
    }

    /// <summary>
    /// 弾種を切り替える
    /// </summary>
    public void SelectAmmo(AmmoType ammoType)
    {
        if (_isPaused || ammoType == _selectedAmmo) return;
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
    /// 1発撃てるなら弾を1つ減らして true を返す（撃てなければ false）
    /// </summary>
    public bool TryConsumeForShot(out AmmoType ammoType)
    {
        ammoType = _selectedAmmo;
        if (_isPaused || _cooldownTimer > 0f) return false;
        int index = (int)_selectedAmmo;
        AmmoData data = _ammoDatas[index];
        if (data == null) return false;
        // 無限弾は数を減らさない
        if (!data.isInfiniteAmmo)
        {
            if (_currentAmmo[index] <= 0)
            {
                return false;
            }

            _currentAmmo[index]--;
            RaiseCount(_selectedAmmo);
        }

        _cooldownTimer = data.cooldownSeconds;
        return true;
    }

    /// <summary>
    /// 弾種ごとの残り弾数を返す
    /// </summary>
    public int GetCurrentAmmo(AmmoType ammoType)
    {
        return _currentAmmo[(int)ammoType];
    }

    /// <summary>
    /// 弾種ごとの最大所持数を返す
    /// </summary>
    public int GetMaxAmmo(AmmoType ammoType)
    {
        return _maxAmmo[(int)ammoType];
    }

    /// <summary>
    /// 残り弾数が最大所持数に達しているか（無限弾は常に true）
    /// </summary>
    public bool IsFull(AmmoType ammoType)
    {
        int index = (int)ammoType;
        AmmoData data = _ammoDatas != null && index < _ammoDatas.Length ? _ammoDatas[index] : null;
        if (data == null || data.isInfiniteAmmo) return true;
        return _currentAmmo[index] >= _maxAmmo[index];
    }

    /// <summary>
    /// 最大所持数を addAmount 発ぶん増やす（残り弾数は増やさないので、拡張後にショップで補充できる）
    /// </summary>
    public void UpgradeMaxAmmo(AmmoType ammoType, int addAmount)
    {
        int index = (int)ammoType;
        AmmoData data = _ammoDatas[index];
        if (data == null || data.isInfiniteAmmo || addAmount <= 0) return;
        _maxAmmo[index] += addAmount;
        RaiseCount(ammoType);
    }

    /// <summary>互換用（残り弾数を返す）</summary>
    public int GetMagazine(AmmoType ammoType) => GetCurrentAmmo(ammoType);
    /// <summary>互換用（最大所持数を返す）</summary>
    public int GetReserve(AmmoType ammoType) => GetMaxAmmo(ammoType);
    /// <summary>互換用（最大所持数を返す）</summary>
    public int GetMagazineCapacity(AmmoType ammoType) => GetMaxAmmo(ammoType);
    /// <summary>互換用（最大所持数を増やす）</summary>
    public void UpgradeMagazine(AmmoType ammoType, int addAmount) => UpgradeMaxAmmo(ammoType, addAmount);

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
    /// 弾をもらったら（ショップ購入・害獣撃破）、最大所持数を超えない範囲で補充する
    /// </summary>
    private void HandleAmmoRefilled(AmmoType ammoType, int amount)
    {
        int index = (int)ammoType;
        AmmoData data = _ammoDatas[index];
        if (data == null || data.isInfiniteAmmo || amount <= 0) return;
        _currentAmmo[index] = Mathf.Min(_currentAmmo[index] + amount, _maxAmmo[index]);
        RaiseCount(ammoType);
    }

    /// <summary>
    /// 指定した弾種の「残り弾数 / 最大所持数」を HUD などへ知らせる
    /// </summary>
    private void RaiseCount(AmmoType ammoType)
    {
        int index = (int)ammoType;
        AmmoData data = _ammoDatas[index];
        if (data == null) return;
        GameEvents.RaiseAmmoCountChanged(ammoType, _currentAmmo[index], _maxAmmo[index], data.isInfiniteAmmo, false);
    }
}
