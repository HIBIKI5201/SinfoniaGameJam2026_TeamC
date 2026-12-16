using SymphonyFramework.FermataModule;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Escキーによるポーズを制御するクラス
/// </summary>
public class PauseController : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private GameFlowManager _gameFlowManager;

    /// <summary>現在 Esc メニューでポーズ中か</summary>
    private bool _isMenuPaused = false;

    private void OnEnable()
    {
        GameEvents.OnPauseResumeRequested += Resume;
    }

    private void OnDisable()
    {
        GameEvents.OnPauseResumeRequested -= Resume;
    }

    private void Update()
    {
        // Escキーが押された瞬間だけ ON/OFF を切り替える
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    /// <summary>ポーズの ON / OFF を今の逆に切り替える</summary>
    public void TogglePause()
    {
        SetPause(!_isMenuPaused);
    }

    /// <summary>ポーズ画面の「再開」ボタンなどから確実に解除したいときに呼ぶ</summary>
    public void Resume()
    {
        SetPause(false);
    }

    /// <summary>ポーズ状態を指定した値（true=停止 / false=再開）にする本体</summary>
    public void SetPause(bool isPaused)
    {
        // ショップ中やゲーム終了後は Esc ポーズを無効にする
        if (_gameFlowManager != null && !_gameFlowManager.CanUserPause) return;
        // ポーズ状態の設定
        _isMenuPaused = isPaused;
        Fermata.SetPause<IGameplayPausable>(_isMenuPaused);
        // UI担当がポーズ画面を出せるように通知
        GameEvents.RaisePauseMenuChanged(_isMenuPaused);

        Debug.Log(_isMenuPaused ? "[Pause] ポーズON" : "[Pause] ポーズOFF");
    }
}
