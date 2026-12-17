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

    [Header("ショップ（3つの配列は同じ順番で並べる）")]
    [Tooltip("ショップで売る弾データ（canBuyInShop が ON のもの）")]
    [SerializeField] private AmmoData[] _shopItems;
    [Tooltip("弾データごとの購入ボタン")]
    [SerializeField] private UnityEngine.UI.Button[] _buyButtons;
    [Tooltip("購入ボタンの文字")]
    [SerializeField] private TMP_Text[] _buyButtonLabels;
    [Tooltip("次の周へ進むボタン")]
    [SerializeField] private UnityEngine.UI.Button _nextLapButton;

    [Header("参照（空なら自動で探す）")]
    [Tooltip("購入処理を行う EconomyManager")]
    [SerializeField] private EconomyManager _economyManager;

    /// <summary>今の所持金（購入ボタンを押せるかの判定に使う）</summary>
    private int _walletMoney = 0;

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
    }

    private void OnDisable()
    {
        GameEvents.OnLapSummaryReady -= HandleLapSummaryReady;
        GameEvents.OnMoneyChanged -= HandleMoneyChanged;
    }

    private void Start()
    {
        // シーン上の EconomyManager を探す（インスペクターで指定済みなら探さない）
        if (_economyManager == null)
        {
            _economyManager = FindFirstObjectByType<EconomyManager>();
        }
    }

    /// <summary>
    /// 周回の集計が終わったらパネルを出して結果を表示する
    /// </summary>
    private void HandleLapSummaryReady(int lap, int escapedPests, int damagedPlots)
    {
        if (_lapResultText != null)
        {
            _lapResultText.text = $"LAP {lap} CLEAR";
        }

        if (_escapedPestsText != null)
        {
            _escapedPestsText.text = $"ESCAPED PESTS: {escapedPests}";
        }

        if (_damagedPlotsText != null)
        {
            _damagedPlotsText.text = $"DAMAGED PLOTS: {damagedPlots}";
        }

        RefreshShop();
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(true);
        }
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
    /// 購入ボタンが押されたときの処理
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

        // 成功すると EconomyManager が OnMoneyChanged を出すので、表示はそこで更新される
        bool isBought = _economyManager.TryBuyAmmo(item);
        string itemName = item != null ? item.ammoType.ToString() : "(none)";
        Debug.Log(isBought ? $"[Shop] {itemName} を購入しました" : $"[Shop] {itemName} を購入できませんでした（お金不足など）");
    }

    /// <summary>
    /// 「NEXT LAP」が押されたらパネルを閉じて次の周へ進む通知を出す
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
    /// 購入ボタンの文字を「BUY SEED x100 $30」のように作る
    /// </summary>
    private void SetupBuyButtonLabels()
    {
        for (int i = 0; i < _buyButtonLabels.Length; i++)
        {
            if (_buyButtonLabels[i] == null || i >= _shopItems.Length || _shopItems[i] == null)
            {
                continue;
            }

            AmmoData item = _shopItems[i];
            _buyButtonLabels[i].text = $"BUY {item.ammoType.ToString().ToUpper()} x{item.shopRefillAmount}  ${item.shopPrice}";
        }
    }

    /// <summary>
    /// 所持金の表示と、購入ボタンの押せる / 押せないを更新する
    /// </summary>
    private void RefreshShop()
    {
        if (_walletText != null)
        {
            _walletText.text = $"WALLET ${_walletMoney}";
        }

        for (int i = 0; i < _buyButtons.Length; i++)
        {
            if (_buyButtons[i] == null)
            {
                continue;
            }

            AmmoData item = i < _shopItems.Length ? _shopItems[i] : null;
            // 売り物があり、ショップで買える設定で、お金が足りているときだけ押せる
            bool canBuy = item != null && item.canBuyInShop && _walletMoney >= item.shopPrice;
            _buyButtons[i].interactable = canBuy;
        }
    }
}
