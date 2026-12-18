using TMPro;
using UnityEngine;

/// <summary>
/// 周回が終わったときに出す「周回リザルト＆簡易ショップ」画面
/// ※このスクリプトは常に表示されているオブジェクトに付け、出し入れするのは _panelRoot だけにする
/// </summary>
public class ShopAndLapResultView : MonoBehaviour
{
    [Header("パネル")]
    [Tooltip("出し入れするパネル本体")]
    [SerializeField] private GameObject _panelRoot;

    [Header("周回リザルト")]
    [Tooltip("終わった周回を表示するテキスト")]
    [SerializeField] private TMP_Text _lapResultText;
    [Tooltip("逃げられた害獣の数を表示するテキスト")]
    [SerializeField] private TMP_Text _escapedPestsText;
    [Tooltip("被害を受けた畑の数を表示するテキスト")]
    [SerializeField] private TMP_Text _damagedPlotsText;
    [Tooltip("所持金を表示するテキスト")]
    [SerializeField] private TMP_Text _walletText;
    [Tooltip("体力を表示するテキスト（空なら出さない）")]
    [SerializeField] private TMP_Text _hpText;

    [Header("被害レポート")]
    [Tooltip("被害レポートの背景（被害なしは緑、被害ありは赤に塗る。空なら塗らない）")]
    [SerializeField] private UnityEngine.UI.Image _damageReportBack;
    [Tooltip("被害がないときの色")]
    [SerializeField] private Color _noDamageColor = new Color(0.31f, 0.66f, 0.27f);
    [Tooltip("被害があるときの色")]
    [SerializeField] private Color _damageColor = new Color(0.85f, 0.27f, 0.21f);
    [Tooltip("被害がないときの背景の絵（空なら絵は変えない）")]
    [SerializeField] private Sprite _noDamageSprite;
    [Tooltip("被害があるときの背景の絵（空なら絵は変えない）")]
    [SerializeField] private Sprite _damageSprite;
    [Tooltip("被害があるときだけ出す警告の斜線（空なら出さない）")]
    [SerializeField] private GameObject _warningStripes;
    [Tooltip("畑1マスあたりの損失の目安（作物1つの値段）")]
    [SerializeField] private int _lossPerPlot = 500;

    [Header("体力回復")]
    [Tooltip("体力回復を買うボタン")]
    [SerializeField] private UnityEngine.UI.Button _healButton;
    [Tooltip("体力回復ボタンの文字")]
    [SerializeField] private TMP_Text _healButtonLabel;
    [Tooltip("体力回復カードの名前の文字（「体力回復 +1」。数字は GameBalance から作る）")]
    [SerializeField] private TMP_Text _healNameText;
    [Tooltip("体力回復カードの説明の文字（「HPを1回復して長く稼ぐ！」。数字は GameBalance から作る）")]
    [SerializeField] private TMP_Text _healDescText;
    [Tooltip("体力回復の値段")]
    [SerializeField] private int _healPrice = 500;

    [Header("マガジン強化")]
    [Tooltip("種マガジン強化を買うボタン")]
    [SerializeField] private UnityEngine.UI.Button _seedMagButton;
    [Tooltip("種マガジン強化ボタンの文字")]
    [SerializeField] private TMP_Text _seedMagButtonLabel;
    [Tooltip("種マガジン強化カードの名前の文字")]
    [SerializeField] private TMP_Text _seedMagNameText;
    [Tooltip("種マガジン強化カードの説明の文字")]
    [SerializeField] private TMP_Text _seedMagDescText;
    [Tooltip("肥料マガジン強化を買うボタン")]
    [SerializeField] private UnityEngine.UI.Button _fertilizerMagButton;
    [Tooltip("肥料マガジン強化ボタンの文字")]
    [SerializeField] private TMP_Text _fertilizerMagButtonLabel;
    [Tooltip("肥料マガジン強化カードの名前の文字")]
    [SerializeField] private TMP_Text _fertilizerMagNameText;
    [Tooltip("肥料マガジン強化カードの説明の文字")]
    [SerializeField] private TMP_Text _fertilizerMagDescText;

    [Header("エンドレスモード")]
    [Tooltip("ここで終了してリザルトへ進むボタン（エンドレスモードのときだけ出す）")]
    [SerializeField] private UnityEngine.UI.Button _finishButton;

    [Header("ショップ（3つの配列は同じ順番で並べる）")]
    [Tooltip("ショップで売る弾データ（canBuyInShop が ON のもの）")]
    [SerializeField] private AmmoData[] _shopItems;
    [Tooltip("弾データごとの購入ボタン")]
    [SerializeField] private UnityEngine.UI.Button[] _buyButtons;
    [Tooltip("購入ボタンの文字")]
    [SerializeField] private TMP_Text[] _buyButtonLabels;
    [Tooltip("商品名の文字（「種の弾 ×100」など）")]
    [SerializeField] private TMP_Text[] _itemNameTexts;
    [Tooltip("次の周へ進むボタン")]
    [SerializeField] private UnityEngine.UI.Button _nextLapButton;

    [Header("参照（空なら自動で探す）")]
    [Tooltip("購入処理を行う EconomyManager")]
    [SerializeField] private EconomyManager _economyManager;
    [Tooltip("体力回復を行う PlayerHealth")]
    [SerializeField] private PlayerHealth _playerHealth;
    [Tooltip("エンドレスを終わらせる GameFlowManager")]
    [SerializeField] private GameFlowManager _gameFlowManager;
    [Tooltip("マガジン強化を行う AmmoController")]
    [SerializeField] private AmmoController _ammoController;
    [Tooltip("残り使える畑の数を調べる StageFieldDamageApplier")]
    [SerializeField] private StageFieldDamageApplier _fieldDamageApplier;
    [Tooltip("購入音を鳴らす GameAudioController")]
    [SerializeField] private GameAudioController _audioController;

    /// <summary>今の所持金（購入ボタンを押せるかの判定に使う）</summary>
    private int _walletMoney = 0;
    /// <summary>今の HP</summary>
    private int _currentHp = 0;
    /// <summary>最大 HP</summary>
    private int _maxHp = 0;

    private void Awake()
    {
        // ボタンを押したときの処理をつなぐ
        for (int i = 0; i < _buyButtons.Length; i++)
        {
            if (_buyButtons[i] == null)
            {
                continue;
            }

            // ラムダの中で i をそのまま使うと最後の値になってしまうため、別の変数にコピーする
            int index = i;
            _buyButtons[i].onClick.AddListener(() => OnClickBuy(index));
        }

        if (_nextLapButton != null)
        {
            _nextLapButton.onClick.AddListener(OnClickNextLap);
        }

        if (_healButton != null)
        {
            _healButton.onClick.AddListener(OnClickHeal);
        }

        if (_seedMagButton != null)
        {
            _seedMagButton.onClick.AddListener(OnClickSeedMagUpgrade);
        }

        if (_fertilizerMagButton != null)
        {
            _fertilizerMagButton.onClick.AddListener(OnClickFertilizerMagUpgrade);
        }

        if (_finishButton != null)
        {
            _finishButton.onClick.AddListener(OnClickFinish);
        }

        SetupBuyButtonLabels();
        RefreshShop();
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(false);
        }
    }

    private void OnEnable()
    {
        GameEvents.OnLapSummaryReady += HandleLapSummaryReady;
        GameEvents.OnMoneyChanged += HandleMoneyChanged;
        GameEvents.OnPlayerHpChanged += HandlePlayerHpChanged;
        GameEvents.OnAmmoCountChanged += HandleAmmoCountChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnLapSummaryReady -= HandleLapSummaryReady;
        GameEvents.OnMoneyChanged -= HandleMoneyChanged;
        GameEvents.OnPlayerHpChanged -= HandlePlayerHpChanged;
        GameEvents.OnAmmoCountChanged -= HandleAmmoCountChanged;
    }

    private void Start()
    {
        // シーン上の EconomyManager を探す（インスペクターで指定済みなら探さない）
        if (_economyManager == null)
        {
            _economyManager = FindFirstObjectByType<EconomyManager>();
        }

        if (_playerHealth == null)
        {
            _playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        if (_gameFlowManager == null)
        {
            _gameFlowManager = FindFirstObjectByType<GameFlowManager>();
        }

        if (_ammoController == null)
        {
            _ammoController = FindFirstObjectByType<AmmoController>();
        }

        if (_fieldDamageApplier == null)
        {
            _fieldDamageApplier = FindFirstObjectByType<StageFieldDamageApplier>();
        }

        if (_audioController == null)
        {
            _audioController = FindFirstObjectByType<GameAudioController>();
        }
    }

    /// <summary>
    /// 周回の集計が終わったらパネルを出して結果を表示する
    /// </summary>
    private void HandleLapSummaryReady(int lap, int escapedPests, int damagedPlots)
    {
        if (_lapResultText != null)
        {
            _lapResultText.text = $"第 {lap} 周 クリア！";
        }

        ShowDamageReport(escapedPests, damagedPlots);
        // エンドレスモードのときだけ「ここで終了」を出す
        if (_finishButton != null)
        {
            _finishButton.gameObject.SetActive(GameModeConfig.IsEndlessMode);
        }

        RefreshShop();
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(true);
        }
    }

    /// <summary>
    /// 被害レポートを出す（被害なしは緑で褒め、被害ありは赤で損失と「二度と植えられない」警告をはっきり見せる）
    /// </summary>
    private void ShowDamageReport(int escapedPests, int damagedPlots)
    {
        bool hasDamage = escapedPests > 0;
        // まだ荒らし処理を走らせる前の表示なので、この周で荒らされる予定の分を引いて「残り使える畑」を計算する
        bool hasPlotInfo = _fieldDamageApplier != null;
        int remainingPlots = hasPlotInfo ? Mathf.Max(0, _fieldDamageApplier.CountAvailablePlots() - damagedPlots) : 0;

        if (_escapedPestsText != null)
        {
            if (!hasDamage)
            {
                _escapedPestsText.text = hasPlotInfo
                    ? $"害獣をすべて撃退！（残り畑：{remainingPlots}マス）"
                    : "害獣をすべて撃退！";
            }
            else if (damagedPlots > 0)
            {
                _escapedPestsText.text = $"逃した害獣：{escapedPests}体　荒らされた畑：{damagedPlots}マス";
            }
            else
            {
                _escapedPestsText.text = $"逃した害獣：{escapedPests}体";
            }
        }

        if (_damagedPlotsText != null)
        {
            if (!hasDamage)
            {
                _damagedPlotsText.text = "畑の被害なし！";
            }
            else if (damagedPlots > 0)
            {
                if (hasPlotInfo && remainingPlots <= 0)
                {
                    _damagedPlotsText.text = "使える畑が 0 マス！次の周へ進むと終了";
                }
                else
                {
                    string remainingText = hasPlotInfo ? $"残り畑：{remainingPlots}マス　" : "";
                    _damagedPlotsText.text = $"{remainingText}損失目安 -{damagedPlots * _lossPerPlot:N0} G\n※荒らされた畑は二度と植えられません";
                }
            }
            else
            {
                _damagedPlotsText.text = "荒らされた畑：0マス";
            }
        }

        if (_damageReportBack != null)
        {
            _damageReportBack.color = hasDamage ? _damageColor : _noDamageColor;
            Sprite backSprite = hasDamage ? _damageSprite : _noDamageSprite;
            if (backSprite != null)
            {
                _damageReportBack.sprite = backSprite;
            }
        }

        if (_warningStripes != null)
        {
            _warningStripes.SetActive(hasDamage);
        }
    }

    /// <summary>
    /// HP が変わったら覚えておき、体力回復ボタンを更新する
    /// </summary>
    private void HandlePlayerHpChanged(int currentHp, int maxHp)
    {
        _currentHp = currentHp;
        _maxHp = maxHp;
        RefreshShop();
    }

    /// <summary>
    /// 体力回復ボタンが押されたら、お金を払って HP を回復する
    /// </summary>
    private void OnClickHeal()
    {
        if (_economyManager == null || _playerHealth == null) return;
        if (_playerHealth.CurrentHp >= _playerHealth.MaxHp) return;   // 満タンなら買わない（お金も減らさない）
        if (!_economyManager.TrySpendMoney(_healPrice)) return;       // お金が足りない
        _playerHealth.Heal(GameBalance.Instance.HealAmount);   // 回復する量は GameBalance で決める
    }

    /// <summary>
    /// 種マガジン強化ボタンが押されたときの処理
    /// </summary>
    private void OnClickSeedMagUpgrade()
    {
        GameBalance balance = GameBalance.Instance;
        TryBuyMagazineUpgrade(AmmoType.Seed, balance.SeedMagUpgradeAmount, balance.SeedMagUpgradePrice);
    }

    /// <summary>
    /// 肥料マガジン強化ボタンが押されたときの処理
    /// </summary>
    private void OnClickFertilizerMagUpgrade()
    {
        GameBalance balance = GameBalance.Instance;
        TryBuyMagazineUpgrade(AmmoType.Fertilizer, balance.FertilizerMagUpgradeAmount, balance.FertilizerMagUpgradePrice);
    }

    /// <summary>
    /// お金を払って指定した弾種の最大所持数を増やす（増えた分もすぐ補充する）
    /// </summary>
    private void TryBuyMagazineUpgrade(AmmoType ammoType, int addAmount, int price)
    {
        if (_economyManager == null || _ammoController == null) return;
        if (!_economyManager.TrySpendMoney(price)) return;
        _ammoController.UpgradeMaxAmmo(ammoType, addAmount);
        if (_audioController != null)
        {
            _audioController.PlayBuy();
        }

        RefreshShop();
        Debug.Log($"[Shop] {ammoType} の最大所持数を +{addAmount} 拡張しました（現在上限：{_ammoController.GetMaxAmmo(ammoType)}）");
    }

    /// <summary>
    /// 「ここで終了」が押されたら、エンドレスを終わってリザルトへ進む
    /// </summary>
    private void OnClickFinish()
    {
        if (_gameFlowManager == null) return;
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(false);
        }

        _gameFlowManager.FinishEndlessRun();
    }

    /// <summary>
    /// 所持金が変わったら、表示と購入ボタンの押せる / 押せないを更新する
    /// </summary>
    private void HandleMoneyChanged(int totalShipmentScore, int walletMoney)
    {
        _walletMoney = walletMoney;
        RefreshShop();
    }

    /// <summary>
    /// 弾数が変わったら、満タン判定や所持数表示をすぐ更新する
    /// </summary>
    private void HandleAmmoCountChanged(AmmoType type, int currentAmmo, int maxAmmo, bool isInfiniteAmmo, bool isInfiniteReserve)
    {
        RefreshShop();
    }

    /// <summary>
    /// 購入ボタンが押されたときの処理（最大所持数に達しているときは買わない）
    /// </summary>
    private void OnClickBuy(int index)
    {
        // 配列の数がずれていても止まらないよう、範囲外なら null にする（TryBuyAmmo は null なら false を返す）
        AmmoData item = index < _shopItems.Length ? _shopItems[index] : null;
        if (_economyManager == null)
        {
            Debug.LogWarning("[Shop] EconomyManager がシーンに無いため購入できません");
            return;
        }

        // 最大所持数に達している弾は購入不可（お金も減らさない）
        if (item != null && _ammoController != null && _ammoController.IsFull(item.ammoType))
        {
            return;
        }

        // 成功すると EconomyManager が OnMoneyChanged / OnAmmoRefilled を出すので、表示はそこで更新される
        bool isBought = _economyManager.TryBuyAmmo(item);
        string itemName = item != null ? item.ammoType.ToString() : "(none)";
        Debug.Log(isBought ? $"[Shop] {itemName} を購入しました" : $"[Shop] {itemName} を購入できませんでした（お金不足など）");
    }

    /// <summary>
    /// 「次の周へ進む」が押されたらパネルを閉じて次の周へ進む通知を出す
    /// </summary>
    private void OnClickNextLap()
    {
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(false);
        }

        GameEvents.RaiseNextLapRequested();
    }

    /// <summary>
    /// 商品名を「種の弾 ×100」、購入ボタンの文字を「30 G で買う」のように作る
    /// </summary>
    private void SetupBuyButtonLabels()
    {
        for (int i = 0; i < _shopItems.Length; i++)
        {
            AmmoData item = _shopItems[i];
            if (item == null)
            {
                continue;
            }

            if (i < _itemNameTexts.Length && _itemNameTexts[i] != null)
            {
                _itemNameTexts[i].text = $"{UiText.AmmoName(item.ammoType)}の弾 ×{item.shopRefillAmount}";
            }

            if (i < _buyButtonLabels.Length && _buyButtonLabels[i] != null)
            {
                _buyButtonLabels[i].text = UiText.Gold(item.shopPrice) + " で買う";
            }
        }
    }

    /// <summary>
    /// 所持金の表示と、購入ボタンの押せる / 押せないを更新する
    /// </summary>
    private void RefreshShop()
    {
        // 体力回復カードの文字（回復量は GameBalance から作る）
        int healAmount = GameBalance.Instance.HealAmount;
        if (_healNameText != null)
        {
            _healNameText.text = $"体力回復 +{healAmount}";
        }

        if (_healDescText != null && string.IsNullOrEmpty(_healDescText.text))
        {
            _healDescText.text = $"HPを{healAmount}回復";
        }

        if (_walletText != null)
        {
            _walletText.text = "所持金 " + UiText.Gold(_walletMoney);
        }

        if (_hpText != null)
        {
            _hpText.text = $"体力 {_currentHp} / {_maxHp}";
        }

        for (int i = 0; i < _buyButtons.Length; i++)
        {
            if (_buyButtons[i] == null)
            {
                continue;
            }

            AmmoData item = i < _shopItems.Length ? _shopItems[i] : null;
            bool isFull = item != null && _ammoController != null && _ammoController.IsFull(item.ammoType);
            // 売り物があり、ショップで買える設定で、満タンではなく、お金が足りているときだけ押せる
            bool canBuy = item != null && item.canBuyInShop && !isFull && _walletMoney >= item.shopPrice;
            _buyButtons[i].interactable = canBuy;

            if (i < _buyButtonLabels.Length && _buyButtonLabels[i] != null && item != null)
            {
                _buyButtonLabels[i].text = isFull ? "満タン" : UiText.Gold(item.shopPrice) + " で買う";
            }
        }

        // 体力回復：HP が減っていて、お金が足りるときだけ押せる
        bool isFullHp = _currentHp >= _maxHp;
        if (_healButton != null)
        {
            _healButton.interactable = !isFullHp && _walletMoney >= _healPrice;
        }

        if (_healButtonLabel != null)
        {
            _healButtonLabel.text = isFullHp ? "HP満タン" : UiText.Gold(_healPrice) + " で買う";
        }

        // マガジン強化（種・肥料）：GameBalance の値から文字と押せるかを更新する
        GameBalance balance = GameBalance.Instance;
        RefreshMagazineUpgradeCard(
            AmmoType.Seed,
            balance.SeedMagUpgradeAmount,
            balance.SeedMagUpgradePrice,
            _seedMagNameText,
            _seedMagDescText,
            _seedMagButton,
            _seedMagButtonLabel);
        RefreshMagazineUpgradeCard(
            AmmoType.Fertilizer,
            balance.FertilizerMagUpgradeAmount,
            balance.FertilizerMagUpgradePrice,
            _fertilizerMagNameText,
            _fertilizerMagDescText,
            _fertilizerMagButton,
            _fertilizerMagButtonLabel);
    }

    /// <summary>
    /// 最大所持数拡張カード1枚ぶんの名前・説明・ボタンを更新する
    /// </summary>
    private void RefreshMagazineUpgradeCard(
        AmmoType ammoType,
        int addAmount,
        int price,
        TMP_Text nameText,
        TMP_Text descText,
        UnityEngine.UI.Button button,
        TMP_Text buttonLabel)
    {
        if (nameText != null)
        {
            nameText.text = $"{UiText.AmmoName(ammoType)} 最大所持数 +{addAmount}";
        }

        if (descText != null)
        {
            if (_ammoController != null)
            {
                int currentMax = _ammoController.GetMaxAmmo(ammoType);
                int currentAmmo = _ammoController.GetCurrentAmmo(ammoType);
                descText.text = $"最大 {currentMax} → {currentMax + addAmount} 発（所持 {currentAmmo}）";
            }
            else
            {
                descText.text = $"最大所持数を +{addAmount} 増やす";
            }
        }

        if (button != null)
        {
            button.interactable = _walletMoney >= price;
        }

        if (buttonLabel != null)
        {
            buttonLabel.text = UiText.Gold(price) + " で拡張";
        }
    }
}
