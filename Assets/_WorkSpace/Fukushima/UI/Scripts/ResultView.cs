using TMPro;
using UnityEngine;

/// <summary>
/// リザルト画面（クリア / ゲームオーバー・最終出荷額・到達周回と RETRY / TITLE ボタン）
/// </summary>
public class ResultView : MonoBehaviour
{
    [Header("表示")]
    [Tooltip("STAGE CLEAR! / GAME OVER を表示するテキスト")]
    [SerializeField] private TMP_Text _headlineText;
    [Tooltip("最終出荷額を表示するテキスト")]
    [SerializeField] private TMP_Text _scoreText;
    [Tooltip("到達した周回を表示するテキスト")]
    [SerializeField] private TMP_Text _reachedLapText;
    [Tooltip("クリアしたときの見出しの色")]
    [SerializeField] private Color _clearColor = new Color(1f, 0.85f, 0.2f);
    [Tooltip("ゲームオーバーのときの見出しの色")]
    [SerializeField] private Color _gameOverColor = new Color(0.9f, 0.25f, 0.25f);

    [Header("ボタン")]
    [Tooltip("もう一度遊ぶボタン")]
    [SerializeField] private UnityEngine.UI.Button _retryButton;
    [Tooltip("タイトルへ戻るボタン")]
    [SerializeField] private UnityEngine.UI.Button _titleButton;

    [Header("参照（空なら自動で探す）")]
    [Tooltip("シーン遷移を行う SceneTransitionManager")]
    [SerializeField] private SceneTransitionManager _sceneTransitionManager;

    private void Awake()
    {
        if (_retryButton != null)
        {
            _retryButton.onClick.AddListener(OnClickRetry);
        }

        if (_titleButton != null)
        {
            _titleButton.onClick.AddListener(OnClickTitle);
        }
    }

    private void Start()
    {
        if (_sceneTransitionManager == null)
        {
            _sceneTransitionManager = FindFirstObjectByType<SceneTransitionManager>();
        }

        ShowResult();
    }

    /// <summary>
    /// GameResultData の中身を読み取って画面に表示する
    /// </summary>
    public void ShowResult()
    {
        bool isCleared = GameResultData.IsCleared;
        if (_headlineText != null)
        {
            _headlineText.text = isCleared ? "STAGE CLEAR!" : "GAME OVER";
            _headlineText.color = isCleared ? _clearColor : _gameOverColor;
        }

        if (_scoreText != null)
        {
            _scoreText.text = $"FINAL SCORE ${GameResultData.FinalShipmentScore}";
        }

        if (_reachedLapText != null)
        {
            _reachedLapText.text = GameModeConfig.IsEndlessMode
                ? $"到達周回：{GameResultData.ReachedLap} 周（エンドレス）"
                : $"到達周回：{GameResultData.ReachedLap} / {GameModeConfig.DefaultMaxLap} 周";
        }
    }

    /// <summary>
    /// 「RETRY」が押されたらゲームシーンをやり直す
    /// </summary>
    private void OnClickRetry()
    {
        if (_sceneTransitionManager == null)
        {
            Debug.LogWarning("[Result] SceneTransitionManager がシーンに無いため RETRY できません");
            return;
        }

        _sceneTransitionManager.GoToGame();
    }

    /// <summary>
    /// 「TITLE」が押されたらタイトルへ戻る
    /// </summary>
    private void OnClickTitle()
    {
        if (_sceneTransitionManager == null)
        {
            Debug.LogWarning("[Result] SceneTransitionManager がシーンに無いため TITLE へ移動できません");
            return;
        }

        _sceneTransitionManager.GoToTitle();
    }
}
