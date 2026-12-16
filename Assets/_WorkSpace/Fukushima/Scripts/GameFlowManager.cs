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
}
