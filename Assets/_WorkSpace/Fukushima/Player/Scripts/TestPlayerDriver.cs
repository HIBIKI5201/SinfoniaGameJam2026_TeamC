using SymphonyFramework.FermataModule;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Test_Player シーン専用。キーボードでダメージ・ポーズ・次の周などを試すドライバ
/// K=自分に1ダメージ  P=ゲームのポーズ切替（Fermata）  L=2周目開始の通知（スタート位置へ戻るか確認）  M=お金+1000（ショップ購入テスト用）
/// </summary>
public class TestPlayerDriver : MonoBehaviour
{
    [Tooltip("ダメージを与えるプレイヤーの HP")]
    [SerializeField] private PlayerHealth _playerHealth;
    [Tooltip("M キーで増やすお金")]
    [SerializeField] private int _testMoney = 1000;

    /// <summary>テストでポーズ中か</summary>
    private bool _isTestPaused = false;

    private void Start()
    {
        if (_playerHealth == null)
        {
            _playerHealth = FindFirstObjectByType<PlayerHealth>();
        }

        Debug.Log("[TestPlayer] Space=ジャンプ 左クリック=射撃 右クリック/ホイール/1/2/3=弾切替 R=リロード  K=自分に1ダメージ P=ポーズ切替 L=2周目へ M=お金+" + _testMoney);
    }

    private void Update()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.kKey.wasPressedThisFrame)
        {
            DamagePlayer();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            TogglePause();
        }

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            StartLapTwo();
        }

        if (Keyboard.current.mKey.wasPressedThisFrame)
        {
            AddMoney();
        }
    }

    /// <summary>
    /// プレイヤーに1ダメージ与える
    /// </summary>
    public void DamagePlayer()
    {
        if (_playerHealth != null)
        {
            _playerHealth.TakeDamage(1);
        }
    }

    /// <summary>
    /// ゲームのポーズ（Fermata）を切り替える
    /// </summary>
    public void TogglePause()
    {
        _isTestPaused = !_isTestPaused;
        Fermata.SetPause<IGameplayPausable>(_isTestPaused);
        Debug.Log(_isTestPaused ? "[TestPlayer] ポーズON" : "[TestPlayer] ポーズOFF");
    }

    /// <summary>
    /// 「2周目が始まった」通知を出す（プレイヤーがスタート位置へ戻るか確認する）
    /// </summary>
    public void StartLapTwo()
    {
        GameEvents.RaiseLapChanged(2, 4);
    }

    /// <summary>
    /// 収穫したことにしてお金を増やす（ショップ購入のテスト用）
    /// </summary>
    public void AddMoney()
    {
        GameEvents.RaiseCropHarvested(_testMoney, Vector3.zero);
    }
}
