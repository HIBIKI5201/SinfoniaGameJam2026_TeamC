using UnityEngine;

/// <summary>
/// タイトル画面（ゲームスタート・エンドレス・あそびかた・ゲーム終了のボタン）
/// ※表示する文字はプレハブ側のテキストに直接書いてある
/// </summary>
public class TitleView : MonoBehaviour
{
    [Header("ボタン")]
    [Tooltip("ゲームを始めるボタン（通常モード・6周）")]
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

    [Header("参照（空なら自動で探す）")]
    [Tooltip("シーン遷移を行う SceneTransitionManager")]
    [SerializeField] private SceneTransitionManager _sceneTransitionManager;

    private void Awake()
    {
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

    private void Start()
    {
        if (_sceneTransitionManager == null)
        {
            _sceneTransitionManager = FindFirstObjectByType<SceneTransitionManager>();
        }
    }

    /// <summary>
    /// 「ゲームスタート」が押されたら、通常モード（6周）でゲームシーンへ進む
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
