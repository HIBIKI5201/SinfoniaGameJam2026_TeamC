using UnityEngine;

/// <summary>
/// Esc ポーズ画面（「ゲームを再開」「タイトルへ戻る」ボタン）
/// ※このスクリプトは常に表示されているオブジェクトに付け、出し入れするのは _panelRoot だけにする
/// </summary>
public class PauseMenuView : MonoBehaviour
{
    [Header("パネル")]
    [Tooltip("出し入れするポーズパネル本体")]
    [SerializeField] private GameObject _panelRoot;

    [Header("ボタン")]
    [Tooltip("ゲームに戻るボタン")]
    [SerializeField] private UnityEngine.UI.Button _resumeButton;
    [Tooltip("タイトルへ戻るボタン")]
    [SerializeField] private UnityEngine.UI.Button _titleButton;

    [Header("参照（空なら自動で探す）")]
    [Tooltip("シーン遷移を行う SceneTransitionManager")]
    [SerializeField] private SceneTransitionManager _sceneTransitionManager;

    private void Awake()
    {
        if (_resumeButton != null)
        {
            _resumeButton.onClick.AddListener(OnClickResume);
        }

        if (_titleButton != null)
        {
            _titleButton.onClick.AddListener(OnClickTitle);
        }

        if (_panelRoot != null)
        {
            _panelRoot.SetActive(false);
        }
    }

    private void OnEnable()
    {
        GameEvents.OnPauseMenuChanged += HandlePauseMenuChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnPauseMenuChanged -= HandlePauseMenuChanged;
    }

    private void Start()
    {
        if (_sceneTransitionManager == null)
        {
            _sceneTransitionManager = FindFirstObjectByType<SceneTransitionManager>();
        }
    }

    /// <summary>
    /// ポーズの開閉に合わせてパネルを出し入れする
    /// </summary>
    private void HandlePauseMenuChanged(bool isPaused)
    {
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(isPaused);
        }
    }

    /// <summary>
    /// 「ゲームを再開」が押されたら再開の通知を出す（実際の再開は PauseController が行う）
    /// </summary>
    private void OnClickResume()
    {
        GameEvents.RaisePauseResumeRequested();
    }

    /// <summary>
    /// 「タイトルへ戻る」が押されたらタイトルへ戻る
    /// </summary>
    private void OnClickTitle()
    {
        if (_sceneTransitionManager == null)
        {
            Debug.LogWarning("[PauseMenu] SceneTransitionManager がシーンに無いため TITLE へ移動できません");
            return;
        }

        _sceneTransitionManager.GoToTitle();
    }
}
