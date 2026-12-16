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
    [Header("テスト用")]
    [Tooltip("ステージクリア時に残った害獣の数")]
    [SerializeField] private int _debugEscapedPests = 2;

    private void OnEnable()
    {
        GameEvents.OnLapGoalReached += HandleLapGoalReached;
    }

    private void OnDisable()
    {
        GameEvents.OnLapGoalReached -= HandleLapGoalReached;
    }

    /// <summary>
    /// ループのゴール到達時に行う処理
    /// </summary>
    private void HandleLapGoalReached()
    {
        if (_isGameFinished) return;                // ゲーム終了してたら何もしない
        Fermata.SetPause<IGameplayPausable>(true);  // プレイ中に一時停止

        if (_currentLap >=  _maxLap)
        {
            _isGameFinished = true;
            Debug.Log("4周完走 クリア");
        }   // 最大周回数に達した場合
        else
        {
            // 通知する
            GameEvents.RaiseLapSummaryReady(_currentLap, _debugEscapedPests, _debugEscapedPests);
        }   // 1～3週目の場合
    }

    /// <summary>
    /// 「次の周回」に進む場合に行う処理
    /// </summary>
    private void HandleNextLapRequested()
    {
        if (_isGameFinished) return;        // ゲーム終了してたら何もしない
        _currentLap++;                      // 周回数を増やす
        // 通知
        GameEvents.RaiseLapChanged(_currentLap, _maxLap);   // 現在の周回と最大周回数を通知
        // ポーズ解除
        Fermata.SetPause<IGameplayPausable>(false);         // 一時停止を解除
    }
}
