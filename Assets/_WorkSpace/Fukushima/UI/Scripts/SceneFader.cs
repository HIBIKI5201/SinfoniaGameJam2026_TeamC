using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// シーン遷移のときに画面を黒くする（暗転）・黒から戻す（明転）ための黒幕
/// ※シーンが変わっても消えないよう DontDestroyOnLoad にする。無ければ GetOrCreate が自動で作る
/// </summary>
public class SceneFader : MonoBehaviour
{
    /// <summary>黒幕の前面度。ほかの Canvas より必ず手前に出す</summary>
    private const int FaderSortingOrder = 999;

    /// <summary>唯一の黒幕（シーンをまたいで使い回す）</summary>
    private static SceneFader _instance;

    /// <summary>黒幕全体の透明度を変える CanvasGroup（0 = 透明、1 = 真っ黒）</summary>
    private CanvasGroup _canvasGroup;
    /// <summary>いま動いているフェードの Tween</summary>
    private Tween _fadeTween;

    /// <summary>
    /// 黒幕を返す。まだ無ければここで作る
    /// </summary>
    public static SceneFader GetOrCreate()
    {
        if (_instance == null)
        {
            GameObject fadeObject = new GameObject("SceneFader");
            _instance = fadeObject.AddComponent<SceneFader>();
        }

        return _instance;
    }

    private void Awake()
    {
        // 黒幕が2つになったら、あとから来たほうを消す
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
        BuildOverlay();
    }

    private void OnDestroy()
    {
        if (_fadeTween != null)
        {
            _fadeTween.Kill();
        }

        if (_instance == this)
        {
            _instance = null;
        }
    }

    /// <summary>
    /// 画面を seconds 秒かけて真っ黒にする（暗転）。終わるまで待てるよう Tween を返す
    /// </summary>
    public Tween FadeOut(float seconds)
    {
        return StartFade(1f, seconds);
    }

    /// <summary>
    /// 画面を seconds 秒かけて黒から元に戻す（明転）。終わるまで待てるよう Tween を返す
    /// </summary>
    public Tween FadeIn(float seconds)
    {
        return StartFade(0f, seconds);
    }

    /// <summary>
    /// 黒幕の透明度を targetAlpha（0〜1）まで変える共通処理
    /// </summary>
    private Tween StartFade(float targetAlpha, float seconds)
    {
        if (_fadeTween != null)
        {
            _fadeTween.Kill();  // 前のフェードが残っていたら止める
        }

        // 黒くなっていく間・黒い間は、ボタンを押せないように画面を覆う
        _canvasGroup.blocksRaycasts = true;

        _fadeTween = _canvasGroup.DOFade(targetAlpha, seconds).SetUpdate(true);   // ポーズ中でも動かす
        if (targetAlpha <= 0f)
        {
            // 完全に透明になったら、ボタンを押せるように戻す
            _fadeTween.OnComplete(() => _canvasGroup.blocksRaycasts = false);
        }

        return _fadeTween;
    }

    /// <summary>
    /// 黒幕の見た目（Canvas・CanvasGroup・黒い Image）をコードで作る
    /// </summary>
    private void BuildOverlay()
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = FaderSortingOrder;
        gameObject.AddComponent<GraphicRaycaster>();

        _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        _canvasGroup.alpha = 0f;                // 最初は透明
        _canvasGroup.blocksRaycasts = false;
        _canvasGroup.interactable = false;

        // 画面いっぱいの黒い Image を子として置く
        GameObject imageObject = new GameObject("Black");
        imageObject.transform.SetParent(transform, false);
        Image image = imageObject.AddComponent<Image>();
        image.color = Color.black;
        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
