using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

/// <summary>
/// タイトル画面（ゲームスタート・エンドレス・あそびかた・ゲーム終了のボタン）
/// ※ゲームの数字が入る文字（あそびかたのヒントと、スタートボタン）は、GameBalance から作って入れる
/// </summary>
public class TitleView : MonoBehaviour
{
    [Header("ボタン")]
    [Tooltip("ゲームを始めるボタン（通常モード）")]
    [SerializeField] private UnityEngine.UI.Button _startButton;
    [Tooltip("エンドレス（無限周回）モードで始めるボタン")]
    [SerializeField] private UnityEngine.UI.Button _endlessButton;
    [Tooltip("ゲームを終了するボタン")]
    [SerializeField] private UnityEngine.UI.Button _quitButton;
    [Tooltip("「あそびかた」パネルを開くボタン")]
    [SerializeField] private UnityEngine.UI.Button _howToPlayButton;
    [Tooltip("「ランキング」パネルを開くボタン")]
    [SerializeField] private UnityEngine.UI.Button _rankingButton;

    [Header("あそびかた・ランキング")]
    [Tooltip("操作説明のパネル（HowToPlayView）")]
    [SerializeField] private HowToPlayView _howToPlayView;
    [Tooltip("ランキングのパネル（RankingView）")]
    [SerializeField] private RankingView _rankingView;

    [Header("数字が入る文字（文章はそのまま、数字だけ GameBalance に同期）")]
    [Tooltip("あそびかたのヒント1（育て方。「水◯回」の数字だけ GameBalance から自動反映）")]
    [SerializeField] private TMP_Text _growTipText;
    [Tooltip("あそびかたのヒント2（害獣を倒すともらえる肥料の数が入る）")]
    [SerializeField] private TMP_Text _rewardTipText;
    [Tooltip("ゲームスタートボタンの文字（周回数が入る）")]
    [SerializeField] private TMP_Text _startButtonLabel;

    [Header("参照（空なら自動で探す）")]
    [Tooltip("シーン遷移を行う SceneTransitionManager")]
    [SerializeField] private SceneTransitionManager _sceneTransitionManager;

    private void Awake()
    {
        SetupBalanceTexts();

        if (_startButton != null)
        {
            _startButton.onClick.AddListener(OnClickStart);
        }

        if (_endlessButton != null)
        {
            _endlessButton.onClick.AddListener(OnClickEndless);
        }

        if (_quitButton != null)
        {
            _quitButton.onClick.AddListener(OnClickQuit);
        }

        if (_howToPlayButton != null)
        {
            _howToPlayButton.onClick.AddListener(OnClickHowToPlay);
        }

        if (_rankingButton != null)
        {
            _rankingButton.onClick.AddListener(OnClickRanking);
        }
    }

    /// <summary>
    /// Inspector / シーン上で編集した文章をそのまま活かしつつ、含まれる数字だけ GameBalance に合わせて自動更新する
    /// ※あそびかたパネルは最初は非表示なので、表示されているこの画面の Awake でまとめて反映する
    /// </summary>
    private void SetupBalanceTexts()
    {
        GameBalance balance = GameBalance.Instance;
        if (_growTipText != null && !string.IsNullOrEmpty(_growTipText.text))
        {
            _growTipText.text = Regex.Replace(_growTipText.text, @"水\d+回", $"水{balance.WaterHitsToGrow}回");
        }

        if (_rewardTipText != null && !string.IsNullOrEmpty(_rewardTipText.text))
        {
            _rewardTipText.text = Regex.Replace(_rewardTipText.text, @"(肥料が\s*\+?)\d+", $"${{1}}{balance.PestRewardFertilizer}");
        }

        if (_startButtonLabel != null && !string.IsNullOrEmpty(_startButtonLabel.text))
        {
            _startButtonLabel.text = Regex.Replace(_startButtonLabel.text, @"（\d+周）", $"（{balance.MaxLap}周）");
        }
    }

    private void Start()
    {
        if (_sceneTransitionManager == null)
        {
            _sceneTransitionManager = FindFirstObjectByType<SceneTransitionManager>();
        }
    }

    /// <summary>
    /// 「ゲームスタート」が押されたら、通常モードでゲームシーンへ進む
    /// </summary>
    private void OnClickStart()
    {
        GameModeConfig.IsEndlessMode = false;
        GoToGame();
    }

    /// <summary>
    /// 「エンドレスモード」が押されたら、無限周回モードでゲームシーンへ進む
    /// </summary>
    private void OnClickEndless()
    {
        GameModeConfig.IsEndlessMode = true;
        GoToGame();
    }

    /// <summary>
    /// ゲームシーンへ進む
    /// </summary>
    private void GoToGame()
    {
        if (_sceneTransitionManager == null)
        {
            Debug.LogWarning("[Title] SceneTransitionManager がシーンに無いため START できません");
            return;
        }

        _sceneTransitionManager.GoToGame();
    }

    /// <summary>
    /// 「あそびかた」が押されたら操作説明のパネルを開く
    /// </summary>
    private void OnClickHowToPlay()
    {
        if (_howToPlayView != null)
        {
            _howToPlayView.Open();
        }
    }

    /// <summary>
    /// 「ランキング」が押されたらランキングパネルを開く（最初は通常モードを表示）
    /// </summary>
    private void OnClickRanking()
    {
        PlayClickSe();
        if (_rankingView != null)
        {
            _rankingView.Open(false, -1);
        }
    }

    private void PlayClickSe()
    {
        foreach (GameAudioController candidate in FindObjectsByType<GameAudioController>(FindObjectsSortMode.None))
        {
            if (candidate != null && candidate.gameObject.scene == gameObject.scene)
            {
                candidate.PlayUiClick();
                return;
            }
        }
    }

    /// <summary>
    /// 「ゲーム終了」が押されたらゲームを終了する（エディタでは再生を止める）
    /// </summary>
    private void OnClickQuit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
