using TMPro;
using UnityEngine;

/// <summary>
/// リザルト画面（クリア / ゲームオーバー・最終出荷額・到達周回・ランクと「もういちど遊ぶ」「タイトルへ戻る」ボタン）
/// </summary>
public class ResultView : MonoBehaviour
{
    [Header("表示")]
    [Tooltip("「ステージクリア！」/「ゲームオーバー」を表示するテキスト")]
    [SerializeField] private TMP_Text _headlineText;
    [Tooltip("ゲームオーバーの理由（畑全滅 / 体力切れ）を表示するテキスト。クリアしたときは隠す")]
    [SerializeField] private TMP_Text _reasonText;
    [Tooltip("最終出荷額を表示するテキスト")]
    [SerializeField] private TMP_Text _scoreText;
    [Tooltip("到達した周回を表示するテキスト")]
    [SerializeField] private TMP_Text _reachedLapText;
    [Tooltip("クリアしたときの見出しの色")]
    [SerializeField] private Color _clearColor = new Color(1f, 0.85f, 0.2f);
    [Tooltip("ゲームオーバーのときの見出しの色")]
    [SerializeField] private Color _gameOverColor = new Color(0.9f, 0.25f, 0.25f);

    [Header("ランク（出荷額で S / A / B / C を決める）")]
    [Tooltip("ランクの文字（S / A / B / C）を表示するテキスト")]
    [SerializeField] private TMP_Text _rankText;
    [Tooltip("ランクのバッジの背景（ランクごとに色を変える。空なら変えない）")]
    [SerializeField] private UnityEngine.UI.Image _rankBadge;
    [Tooltip("S ランクになる出荷額")]
    [SerializeField] private int _rankSScore = 6000;
    [Tooltip("A ランクになる出荷額")]
    [SerializeField] private int _rankAScore = 3500;
    [Tooltip("B ランクになる出荷額（これより少ないと C）")]
    [SerializeField] private int _rankBScore = 1500;
    [Tooltip("ランクの色（S / A / B / C の順）")]
    [SerializeField] private Color[] _rankColors =
    {
        new Color(1f, 0.82f, 0.3f),  // S 金
        new Color(0.85f, 0.27f, 0.21f), // A 赤
        new Color(0.24f, 0.52f, 0.78f), // B 青
        new Color(0.31f, 0.66f, 0.27f)  // C 緑
    };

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
            _headlineText.text = isCleared ? "ステージクリア！" : "ゲームオーバー";
            _headlineText.color = isCleared ? _clearColor : _gameOverColor;
        }

        if (_reasonText != null)
        {
            // クリアしたときは理由を出さない。ゲームオーバーのときは、畑全滅か体力切れかを出し分ける
            _reasonText.gameObject.SetActive(!isCleared);
            _reasonText.text = GameModeConfig.IsAllFieldsRuined
                ? "すべての畑が荒らされてしまった…"
                : "体力が尽きてしまった…";
        }

        if (_scoreText != null)
        {
            _scoreText.text = "最終出荷額：" + UiText.Gold(GameResultData.FinalShipmentScore);
        }

        if (_reachedLapText != null)
        {
            _reachedLapText.text = GameModeConfig.IsEndlessMode
                ? $"到達周回：{GameResultData.ReachedLap} 周（エンドレス）"
                : $"到達周回：{GameResultData.ReachedLap} / {GameModeConfig.DefaultMaxLap} 周";
        }

        ShowRank(GameResultData.FinalShipmentScore);
    }

    /// <summary>
    /// 出荷額からランク（S / A / B / C）を決めて、文字とバッジの色を変える
    /// </summary>
    private void ShowRank(int score)
    {
        string rank;
        int colorIndex;
        if (score >= _rankSScore)
        {
            rank = "S";
            colorIndex = 0;
        }
        else if (score >= _rankAScore)
        {
            rank = "A";
            colorIndex = 1;
        }
        else if (score >= _rankBScore)
        {
            rank = "B";
            colorIndex = 2;
        }
        else
        {
            rank = "C";
            colorIndex = 3;
        }

        if (_rankText != null)
        {
            _rankText.text = rank;
        }

        if (_rankBadge != null && colorIndex < _rankColors.Length)
        {
            _rankBadge.color = _rankColors[colorIndex];
        }
    }

    /// <summary>
    /// 「もういちど遊ぶ」が押されたらゲームシーンをやり直す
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
    /// 「タイトルへ戻る」が押されたらタイトルへ戻る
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
