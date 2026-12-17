using SymphonyFramework.FermataModule;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    [Tooltip("最大周回数")]
    [SerializeField] private int _maxLap = 4;
    [Header("参照")]
    [SerializeField] private EconomyManager _economyManager;
    [SerializeField] private SceneTransitionManager _sceneTransitionManager;
    [Tooltip("害獣を出して残り数を数える LapPestSpawner（空ならシーンから探す。無ければテスト用の値を使う）")]
    [SerializeField] private LapPestSpawner _pestSpawner;
    [Tooltip("逃げた害獣の数だけ畑を減らす StageFieldDamageApplier（空ならシーンから探す）")]
    [SerializeField] private StageFieldDamageApplier _fieldDamageApplier;
    /// <summary>現在の周回数</summary>
    private int _currentLap = 1;
    /// <summary>クリア・ゲームオーバー済みか？</summary>
    private bool _isGameFinished = false;
    /// <summary>周回間ショップで「次の周へ」待ちか？</summary>
    private bool _isInShop = false;
    /// <summary>ゴール時に逃げられた害獣の数（次の周へ進むときに畑を減らすために覚えておく）</summary>
    private int _pendingEscapedPests = 0;
    // プロパティ
    /// <summary>プレイヤーが Esc でポーズ切替できる状態か</summary>
    public bool CanUserPause => !_isGameFinished && !_isInShop;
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
        // ステージ側の参照（インスペクターで指定していなければシーンから探す）
        if (_pestSpawner == null) _pestSpawner = FindFirstObjectByType<LapPestSpawner>();
        if (_fieldDamageApplier == null) _fieldDamageApplier = FindFirstObjectByType<StageFieldDamageApplier>();
        // 初期化
        _currentLap = 1;        // 現在の周回数を1に
        _isGameFinished = false;// ゲーム終了状態を偽に
        _isInShop = false;      // ショップ待ち状態を偽に
        _pendingEscapedPests = 0;// 逃げられた害獣数を0に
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
        // 逃げられた害獣の数（ステージが無いシーンではテスト用の値を使う）
        int escapedPests = _pestSpawner != null ? _pestSpawner.GetRemainingPestCount() : _debugEscapedPests;
        _pendingEscapedPests = escapedPests;        // 次の周へ進むときに畑を減らすため覚えておく

        if (_currentLap >=  _maxLap)
        {
            _isGameFinished = true;                                                         // ゴールフラグを立てる
            // スコア保存
            int score = _economyManager != null ? _economyManager.TotalShipmentScore : 0;   // スコアを EconomyManager から読み取る
            GameResultData.SetResult(score, true, _currentLap);                             // リザルトデータを保存する
            Debug.Log("4周完走 クリア");
            // リザルトシーンへ遷移
            if (_sceneTransitionManager != null) _sceneTransitionManager.GoToResult();
        }   // 最大周回数に達した場合
        else
        {
            _isInShop = true;   // ショップに入った状態にする
            // 被害を受ける予定の畑の数（ここではまだ減らさない。ステージが無ければ害獣数と同じにする）
            int damagedPlots = _fieldDamageApplier != null ? _fieldDamageApplier.PreviewDamageCount(escapedPests) : escapedPests;
            // 通知する
            GameEvents.RaiseLapSummaryReady(_currentLap, escapedPests, damagedPlots);
        }   // 1～3週目の場合
    }

    /// <summary>
    /// 「次の周回」に進む場合に行う処理
    /// </summary>
    private void HandleNextLapRequested()
    {
        if (_isGameFinished || !_isInShop) return;  // ゲーム終了、ショップ中じゃないなら何もしない
        _isInShop = false;                          // ショップから抜ける
        // 逃げられた害獣の数だけ、育っている畑を減らす
        if (_fieldDamageApplier != null && _pendingEscapedPests > 0)
        {
            _fieldDamageApplier.ApplyPestDamage(_pendingEscapedPests);
        }

        _pendingEscapedPests = 0;                   // 使い終わったので0に戻す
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
        if (_isGameFinished) return;                                                    // ゲームがすでに終了していれば抜ける
        _isGameFinished = true;                                                         // ゲーム終了を真に
        Fermata.SetPause<IGameplayPausable>(true);                                      // プレイを一時停止
        // スコア保存
        int score = _economyManager != null ? _economyManager.TotalShipmentScore : 0;   // スコアを EconomyManager から読み取る
        GameResultData.SetResult(score, false, _currentLap);                            // リザルトデータを保存する   
        Debug.Log("HP 0 途中終了");
        // リザルトシーンへ遷移       
        if (_sceneTransitionManager != null) _sceneTransitionManager.GoToResult();
    }
}
