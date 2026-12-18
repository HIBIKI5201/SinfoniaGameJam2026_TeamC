using DG.Tweening;
using SymphonyFramework.AttaccaModule;
using SymphonyFramework.Exceptions;
using SymphonyFramework.FermataModule;
using SymphonyFramework.SonorityModule;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEngine.EventSystems;

/// <summary>
/// シーン遷移を行うクラス（暗転・明転と BGM のフェードアウトつき）
/// </summary>
public class SceneTransitionManager : MonoBehaviour
{
    [Header("フェード")]
    [Tooltip("暗転・明転・BGM のフェードアウトにかける秒数")]
    [SerializeField] private float _fadeSeconds = 0.35f;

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

        // 遷移の途中でこのオブジェクトが消えても使えるよう、先に手元へ控えておく
        float fadeSeconds = _fadeSeconds;
        SceneFader fader = SceneFader.GetOrCreate();

        try
        {
            // 暗転している間にボタンを押されないよう、今のシーンの EventSystem を止める
            // ※Attacca は一時的に新旧のシーンを同時に読み込むので、EventSystem が2つになる警告も防げる
            // ※AudioListener は止めない（止めるとボタンのクリック音が聞こえなくなるため）
            foreach (var eventSystem in FindObjectsByType<EventSystem>(FindObjectsSortMode.None))
            {
                eventSystem.enabled = false;
            }

            // 画面の暗転と、いま流れている BGM のフェードアウトを同時に始める
            Tween fadeTween = fader.FadeOut(fadeSeconds);
            Tween bgmTween = null;
            AudioSource bgmSource = null;
            if (TryGetBgmSource(out bgmSource) && bgmSource.isPlaying)
            {
                bgmSource.DOKill();
                bgmTween = bgmSource.DOFade(0f, fadeSeconds).SetUpdate(true);
            }

            await fadeTween.AsyncWaitForCompletion();
            if (bgmTween != null)
            {
                await bgmTween.AsyncWaitForCompletion();
            }

            // 前の曲を確実に止める
            // ※フェードの Tween を残したままにすると、次のシーンで同じ AudioSource を鳴らしたときに
            //   音量を 0 に引っぱって無音になるので、止める前に必ず DOKill する
            if (bgmSource != null)
            {
                bgmSource.DOKill();
                bgmSource.Stop();
            }

            // ポーズ状態のまま次シーンへ行かないよう必ず解除
            // ※暗転が終わるまでは解除しない（解除すると、暗転中にゲームが動き出して見えてしまう）
            Fermata.SetPause<IGameplayPausable>(false);

            // Attacca は一時的に Additive ロードするため、Global Light 2D 重複エラーを防止
            // ※暗転が終わってから消す（先に消すと、暗転中に画面が暗くなってしまう）
            foreach (var light2D in FindObjectsByType<Light2D>(FindObjectsSortMode.None))
            {
                if (light2D.lightType == Light2D.LightType.Global)
                {
                    light2D.enabled = false;
                }
            }

            await Attacca.LoadAsync(targetScene.ToString(), mode: LoadSceneMode.Single);
        }
        finally
        {
            // 新しいシーンを見せる（ロードに失敗しても、黒いまま固まらないよう必ず明転する）
            if (fader != null)
            {
                fader.FadeIn(fadeSeconds);
            }

            _isLoading = false;
        }
    }

    /// <summary>
    /// Sonority から BGM 用の AudioSource をもらう（もらえなければ false）
    /// </summary>
    private bool TryGetBgmSource(out AudioSource source)
    {
        source = null;
        try
        {
            return Sonority.TryGetSource(AudioGroupTypeEnum.BGM.ToString(), out source);
        }
        catch (NotInitializedException)
        {
            // Sonority が無効・未初期化でも、遷移は止めない
            return false;
        }
    }
}
