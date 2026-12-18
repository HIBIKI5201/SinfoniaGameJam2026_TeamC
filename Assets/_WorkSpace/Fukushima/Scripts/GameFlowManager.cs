using SymphonyFramework.FermataModule;
using UnityEngine;

public class GameFlowManager : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private EconomyManager _economyManager;
    [SerializeField] private SceneTransitionManager _sceneTransitionManager;
    [Tooltip("害獣を出して残り数を数える LapPestSpawner（空ならシーンから探す。無ければテスト用の値を使う）")]
    [SerializeField] private LapPestSpawner _pestSpawner;
    [Tooltip("逃げた害獣の数だけ畑を減らす StageFieldDamageApplier（空ならシーンから探す）")]
    [SerializeField] private StageFieldDamageApplier _fieldDamageApplier;
    [Tooltip("開始・再開のときに「3・2・1・スタート！」を出す StartCountdownView（空ならシーンから探す。無ければカウントダウンなしで始める）")]
    [SerializeField] private StartCountdownView _countdownView;
    [Tooltip("カウントダウンが終わらないときの保険。この秒数たったら強制的に再開する")]
    [SerializeField] private float _countdownTimeoutSeconds = 8f;
    /// <summary>現在の周回数</summary>
    private int _currentLap = 1;
    /// <summary>クリア・ゲームオーバー済みか？</summary>
    private bool _isGameFinished = false;
    /// <summary>周回間ショップで「次の周へ」待ちか？</summary>
    private bool _isInShop = false;
    /// <summary>開始・再開のカウントダウン中か？（この間はゲームを止めたままにして、Esc ポーズも無効にする）</summary>
    private bool _isCountingDown = false;
    /// <summary>カウントダウンの保険の締め切り時刻（Time.unscaledTime）</summary>
    private float _countdownDeadline = 0f;
    /// <summary>ゴール時に逃げられた害獣の数（次の周へ進むときに畑を減らすために覚えておく）</summary>
    private int _pendingEscapedPests = 0;
    // プロパティ
    /// <summary>プレイヤーが Esc でポーズ切替できる状態か</summary>
    public bool CanUserPause => !_isGameFinished && !_isInShop && !_isCountingDown;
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
        GameModeConfig.IsAllFieldsRuined = false;   // 新しいゲームなので、前回の「畑全滅」の記録を消す
        GameModeConfig.HasRecordedRanking = false;  // 新しいゲームなので、今回の結果をランキングへ登録できるように戻す
        if (_countdownView == null) _countdownView = FindFirstObjectByType<StartCountdownView>();
        _isCountingDown = false;
        // 現在周回数を通知
        GameEvents.RaiseLapChanged(_currentLap, GetNotifyMaxLap());
        // 「3・2・1・スタート！」を出して、終わったらプレイを始める（それまでは止めておく）
        BeginCountdown(true);
    }

    private void Update()
    {
        // 保険：カウントダウンが何かの理由で終わらなくても、時間がたったら必ず再開する
        if (_isCountingDown && Time.unscaledTime > _countdownDeadline)
        {
            Debug.LogWarning("[GameFlow] カウントダウンが終わらないため、強制的に再開します");
            FinishCountdown();
        }
    }

    /// <summary>
    /// プレイを止めたままカウントダウンを始める（withNumbers = true なら 3・2・1 つき、false なら「スタート！」だけ）
    /// </summary>
    private void BeginCountdown(bool withNumbers)
    {
        _isCountingDown = true;
        _countdownDeadline = Time.unscaledTime + _countdownTimeoutSeconds;
        Fermata.SetPause<IGameplayPausable>(true);      // カウントダウン中はプレイを止める

        if (_countdownView != null)
        {
            _countdownView.Play(withNumbers, FinishCountdown);  // 「スタート！」が出た瞬間に FinishCountdown が呼ばれる
        }
        else
        {
            FinishCountdown();  // 表示するものが無ければ、待たずにすぐ始める
        }
    }

    /// <summary>
    /// カウントダウンを終えて、プレイを動かし始める
    /// </summary>
    private void FinishCountdown()
    {
        if (!_isCountingDown) return;       // 二重に呼ばれても 1 回だけ処理する
        _isCountingDown = false;
        if (_isGameFinished) return;        // 途中でゲームが終わっていたら、止めたままにする
        Fermata.SetPause<IGameplayPausable>(false);
    }

    /// <summary>
    /// 周回の通知に使う最大周回数（エンドレスモードでは 0 を送り、「無限」の合図にする）
    /// </summary>
    private int GetNotifyMaxLap()
    {
        return GameModeConfig.IsEndlessMode ? 0 : GameBalance.Instance.MaxLap;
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

        // エンドレスモードでは最大周回数で終わらず、ずっとショップへ進む
        if (!GameModeConfig.IsEndlessMode && _currentLap >= GameBalance.Instance.MaxLap)
        {
            _isGameFinished = true;                                                         // ゴールフラグを立てる
            // スコア保存
            int score = _economyManager != null ? _economyManager.TotalShipmentScore : 0;   // スコアを EconomyManager から読み取る
            GameResultData.SetResult(score, true, _currentLap);                             // リザルトデータを保存する
            Debug.Log($"{GameBalance.Instance.MaxLap}周完走 クリア");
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
        }   // 最後の周より前（エンドレスでは毎周）の場合
    }

    /// <summary>
    /// エンドレスモードで、ショップの「ここで終了」が押されたときにクリア扱いでリザルトへ進む
    /// </summary>
    public void FinishEndlessRun()
    {
        if (_isGameFinished || !_isInShop) return;  // ゲーム終了済み、ショップ中じゃないなら何もしない
        _isGameFinished = true;
        _isInShop = false;
        int score = _economyManager != null ? _economyManager.TotalShipmentScore : 0;
        GameResultData.SetResult(score, true, _currentLap);
        Debug.Log($"エンドレス {_currentLap}周で終了");
        if (_sceneTransitionManager != null) _sceneTransitionManager.GoToResult();
    }

    /// <summary>
    /// 「次の周回」に進む場合に行う処理
    /// </summary>
    private void HandleNextLapRequested()
    {
        if (_isGameFinished || !_isInShop) return;  // ゲーム終了、ショップ中じゃないなら何もしない
        _isInShop = false;                          // ショップから抜ける
        // 逃げられた害獣の数だけ、畑を荒らす（荒らされた畑には二度と種をまけない）
        if (_fieldDamageApplier != null && _pendingEscapedPests > 0)
        {
            _fieldDamageApplier.ApplyPestDamage(_pendingEscapedPests);
            // 種をまける畑が 0 マスになったら、体力が 0 になったときと同じようにゲームオーバー（エンドレスも同じ）
            if (_fieldDamageApplier.CountAvailablePlots() <= 0)
            {
                HandleAllFieldsRuined();
                return;
            }
        }

        _pendingEscapedPests = 0;                   // 使い終わったので0に戻す
        _currentLap++;                              // 周回数を増やす
        // 通知
        GameEvents.RaiseLapChanged(_currentLap, GetNotifyMaxLap());   // 現在の周回と最大周回数を通知
        // ポーズ解除
        BeginCountdown(false);                              // 「スタート！」を出してから、一時停止を解除する
    }

    /// <summary>
    /// 種をまける畑がなくなった（畑全滅）ときに行う処理。ゲームオーバーとしてリザルトへ進む
    /// </summary>
    private void HandleAllFieldsRuined()
    {
        _isGameFinished = true;                                                         // ゲーム終了を真に
        _pendingEscapedPests = 0;
        GameModeConfig.IsAllFieldsRuined = true;                                        // リザルトで「畑全滅」と出すために覚えておく
        Fermata.SetPause<IGameplayPausable>(true);                                      // プレイを一時停止
        int score = _economyManager != null ? _economyManager.TotalShipmentScore : 0;   // スコアを EconomyManager から読み取る
        GameResultData.SetResult(score, false, _currentLap);                            // クリアしていない（ゲームオーバー）として保存する
        Debug.Log($"畑全滅 {_currentLap}周目で終了");
        if (_sceneTransitionManager != null) _sceneTransitionManager.GoToResult();
    }

    /// <summary>
    /// プレイヤーの体力が0になった際（死んだとき）に行う処理
    /// </summary>
    private void HandlePlayerDead()
    {
        if (_isGameFinished) return;                                                    // ゲームがすでに終了していれば抜ける
        _isGameFinished = true;                                                         // ゲーム終了を真に
        GameModeConfig.IsAllFieldsRuined = false;                                       // 終了の理由は「体力切れ」
        Fermata.SetPause<IGameplayPausable>(true);                                      // プレイを一時停止
        // スコア保存
        int score = _economyManager != null ? _economyManager.TotalShipmentScore : 0;   // スコアを EconomyManager から読み取る
        GameResultData.SetResult(score, false, _currentLap);                            // リザルトデータを保存する   
        Debug.Log("HP 0 途中終了");
        // リザルトシーンへ遷移       
        if (_sceneTransitionManager != null) _sceneTransitionManager.GoToResult();
    }
}
