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

    [Header("あそびかた")]
    [Tooltip("操作説明のパネル（HowToPlayView）")]
    [SerializeField] private HowToPlayView _howToPlayView;

    [Header("数字が入る文字（GameBalance から作って入れる）")]
    [Tooltip("あそびかたのヒント1（育て方。水の回数が入る）")]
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
    }

    /// <summary>
    /// 数字が入る文字を、GameBalance の数字から作って入れる（数字を変えても文字を直さなくてよい）
    /// ※あそびかたパネルは最初は非表示なので、表示されているこの画面の Awake でまとめて入れる
    /// </summary>
    private void SetupBalanceTexts()
    {
        GameBalance balance = GameBalance.Instance;
        if (_growTipText != null)
        {
            _growTipText.text = $"種をまき、水{balance.WaterHitsToGrow}回か肥料1発で育つ！\n育ったトマトにふれると自動で収穫";
        }

        if (_rewardTipText != null)
        {
            _rewardTipText.text = $"害獣（ブタ・コウモリ）をたおすと\n肥料が +{balance.PestRewardFertilizer} もらえる！";
        }

        if (_startButtonLabel != null)
        {
            _startButtonLabel.text = $"ゲームスタート（{balance.MaxLap}周）";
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
