using UnityEngine;
using SymphonyFramework.AttaccaModule;
using SymphonyFramework.FermataModule;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;

/// <summary>
/// シーン遷移を行うクラス
/// </summary>
public class SceneTransitionManager : MonoBehaviour
{
    /// <summary>ロード中の連打防止フラグ</summary>
    private bool _isLoading = false;

    /// <summary>タイトルシーンへ遷移する</summary>
    public void GoToTitle()
    {
        LoadSceneAsync(SceneListEnum.TitleScene);
    }

    /// <summary>ゲームシーンへ遷移する（リトライ時は結果をリセット）</summary>
    public void GoToGame()
    {
        GameResultData.Reset();
        LoadSceneAsync(SceneListEnum.GameScene);
    }

    /// <summary>リザルトシーンへ遷移する</summary>
    public void GoToResult()
    {
        LoadSceneAsync(SceneListEnum.ResultScene);
    }

    /// <summary>実際のシーン遷移処理（共通）</summary>
    private async void LoadSceneAsync(SceneListEnum targetScene)
    {
        if (_isLoading) return; // ボタン連打による二重ロード防止
        _isLoading = true;

        try
        {
            // ポーズ状態のまま次シーンへ行かないよう必ず解除
            Fermata.SetPause<IGameplayPausable>(false);

            // Attacca は一時的に Additive ロードするため、Global Light 2D 重複エラーを防止
            foreach (var light2D in FindObjectsByType<Light2D>(FindObjectsSortMode.None))
            {
                if (light2D.lightType == Light2D.LightType.Global)
                {
                    light2D.enabled = false;
                }
            }

            // 同じ理由で、EventSystem が2つになる警告も防ぐ（今のシーンの分を止める）
            // ※AudioListener は止めない（止めるとボタンのクリック音が聞こえなくなるため）
            foreach (var eventSystem in FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
            {
                eventSystem.enabled = false;
            }

            await Attacca.LoadAsync(targetScene.ToString(), mode: LoadSceneMode.Single);
        }
        finally
        {
            _isLoading = false;
        }
    }
}
