using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// キーボード操作でGameEventsを手動発火させるデバッグ用クラス
/// </summary>
public class DebugEventSender : MonoBehaviour
{
    [Header("弾薬設定")]
    [Tooltip("1キーで選択する弾薬")]
    [SerializeField] private AmmoData _ammo1;

    [Tooltip("2キーで選択する弾薬")]
    [SerializeField] private AmmoData _ammo2;

    [Tooltip("3キーで選択する弾薬")]
    [SerializeField] private AmmoData _ammo3;

    [Header("HP設定")]
    [Tooltip("最大HP")]
    [SerializeField] private int _maxHp = 100;

    [Tooltip("初期HP")]
    [SerializeField] private int _currentHp = 100;

    [Tooltip("Hキーで減少するHP")]
    [SerializeField] private int _hpDamage = 10;

    [Header("お金設定")]
    [Tooltip("現在の累計出荷額")]
    [SerializeField] private int _totalShipmentScore = 0;

    [Tooltip("現在の所持金")]
    [SerializeField] private int _walletMoney = 0;

    [Tooltip("Mキーで増加するお金")]
    [SerializeField] private int _moneyIncrease = 100;

    [Header("周回リザルト設定")]
    [Tooltip("終了した周回")]
    [SerializeField] private int _lap = 1;

    [Tooltip("逃げられた害獣数")]
    [SerializeField] private int _escapedPests = 2;

    [Tooltip("被害畑数")]
    [SerializeField] private int _damagedFields = 1;

    private void Update()
    {
        Debug.Log("DebugEventSenderのUpdateが実行されています");

        if (Keyboard.current == null)
        {
            return;
        }
        if (Keyboard.current == null)
        {
            return;
        }

        // 弾薬切り替え
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            Debug.Log("1キーが押されました");
            SelectAmmo(_ammo1);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            Debug.Log("2キーが押されました");
            SelectAmmo(_ammo2);
        }

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            Debug.Log("3キーが押されました");
            SelectAmmo(_ammo3);
        }

        // HP減少
        if (Keyboard.current.hKey.wasPressedThisFrame)
        {
            Debug.Log("Hキーが押されました");
            DamagePlayer();
        }

        // お金増加
        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            Debug.Log("Mキーが押されました");
            AddMoney();
        }

        // 周回リザルト
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            Debug.Log("Lキーが押されました");
            SendLapResult();
        }
    }

    /// <summary>
    /// 弾薬を選択する
    /// </summary>
    private void SelectAmmo(AmmoData ammoData)
    {
        if (ammoData == null)
        {
            Debug.LogError("AmmoDataが設定されていません。");
            return;
        }

        GameEvents.RaiseAmmoSelected(ammoData.ammoType);

        Debug.Log($"弾薬選択：{ammoData.displayName}");
    }

    /// <summary>
    /// プレイヤーのHPを減少させる
    /// </summary>
    private void DamagePlayer()
    {
        _currentHp = Mathf.Max(0, _currentHp - _hpDamage);

        GameEvents.RaisePlayerHpChanged(_currentHp, _maxHp);

        Debug.Log($"HP変更：{_currentHp} / {_maxHp}");

        if (_currentHp <= 0)
        {
            GameEvents.RaisePlayerDead();
        }
    }

    /// <summary>
    /// 所持金を増加させる
    /// </summary>
    private void AddMoney()
   {
        _walletMoney += _moneyIncrease;

        GameEvents.RaiseMoneyChanged(
            _totalShipmentScore,
            _walletMoney
        );

        Debug.Log($"所持金変更：{_walletMoney}");
    }
   

    /// <summary>
    /// 周回リザルトを通知する
    /// </summary>
    private void SendLapResult()
    {
        GameEvents.RaiseLapSummaryReady(
            _lap,
            _escapedPests,
            _damagedFields
        );

        Debug.Log($"周回リザルト：周回 {_lap}、逃げた害獣 {_escapedPests}、被害畑 {_damagedFields}");
    }
}
