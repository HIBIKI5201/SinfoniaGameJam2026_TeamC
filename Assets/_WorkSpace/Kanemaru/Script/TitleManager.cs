using UnityEngine;
using UnityEngine.SceneManagement;


public class TitleManager : MonoBehaviour
{
    [SerializeField] private string _gameSceneName = "GameTestScene";
    [Header("UI Settings")]
    [SerializeField] private GameObject _optionPanel;

    // ゲームを開始する
    public void StartGame()
    {
        SceneManager.LoadScene(_gameSceneName);
    }
    // オプション画面を開く
    public void OpenOptions()
    {
        _optionPanel.SetActive(true);
    }

    // オプション画面を閉じる
    public void CloseOptions()
    {
        _optionPanel.SetActive(false);
    }

    // ゲーム終了
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
