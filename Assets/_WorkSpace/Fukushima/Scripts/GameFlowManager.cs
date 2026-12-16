using SymphonyFramework.FermataModule;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    [Tooltip("最大周回数")]
    [SerializeField] private int _maxLap = 4;
    /// <summary>現在の周回数</summary>
    private int _currentLap = 1;
    /// <summary>クリア・ゲームオーバー済みか？</summary>
    private bool _isGameFinished = false;
    /// <summary>周回間ショップで「次の周へ」待ちか？</summary>
    private bool _isInShop = false;
    [Header("テスト用")]
    [Tooltip("ステージクリア時に残った害獣の数")]
    [SerializeField] private int _debugEscapedPests = 2;

    private void OnEnable()
    {
        GameEvents.OnLapGoalReached += HandleLapGoalReached;
        GameEvents.OnNextLapRequested += HandleNextLapRequested;
        GameEvents.OnPlayerDead += HandlePlayerDead;
    }

    private void OnDisable()
    {
        GameEvents.OnLapGoalReached -= HandleLapGoalReached;
        GameEvents.OnNextLapRequested -= HandleNextLapRequested;
        GameEvents.OnPlayerDead -= HandlePlayerDead;
    }

    private void Start()
    {
        // 初期化
        _currentLap = 1;        // 現在の周回数を1に
        _isGameFinished = false;// ゲーム終了状態を偽に
        _isInShop = false;      // ショップ待ち状態を偽に
        // ポーズ解除
        Fermata.SetPause<IGameplayPausable>(false);
        // 現在周回数を通知
        GameEvents.RaiseLapChanged(_currentLap, _maxLap);
    }

    /// <summary>
    /// ループのゴール到達時に行う処理
    /// </summary>
    private void HandleLapGoalReached()
    {
        if (_isGameFinished || _isInShop) return;   // ゲーム終了、ショップ中なら何もしない
        Fermata.SetPause<IGameplayPausable>(true);  // プレイ中に一時停止

        if (_currentLap >=  _maxLap)
        {
            _isGameFinished = true;
            Debug.Log("4周完走 クリア");
        }   // 最大周回数に達した場合
        else
        {
            _isInShop = true;   // ショップに入った状態にする
            // 通知する
            GameEvents.RaiseLapSummaryReady(_currentLap, _debugEscapedPests, _debugEscapedPests);
        }   // 1～3週目の場合
    }

    /// <summary>
    /// 「次の周回」に進む場合に行う処理
    /// </summary>
    private void HandleNextLapRequested()
    {
        if (_isGameFinished || !_isInShop) return;  // ゲーム終了、ショップ中じゃないなら何もしない
        _isInShop = false;                          // ショップから抜ける
        _currentLap++;                              // 周回数を増やす
        // 通知
        GameEvents.RaiseLapChanged(_currentLap, _maxLap);   // 現在の周回と最大周回数を通知
        // ポーズ解除
        Fermata.SetPause<IGameplayPausable>(false);         // 一時停止を解除
    }

    /// <summary>
    /// プレイヤーの体力が0になった際（死んだとき）に行う処理
    /// </summary>
    private void HandlePlayerDead()
    {
        if (_isGameFinished) return;                // ゲームがすでに終了していれば抜ける
        _isGameFinished = true;                     // ゲーム終了を真に
        Fermata.SetPause<IGameplayPausable>(true);  // プレイを一時停止
        Debug.Log("HP 0 途中終了");
    }
}
