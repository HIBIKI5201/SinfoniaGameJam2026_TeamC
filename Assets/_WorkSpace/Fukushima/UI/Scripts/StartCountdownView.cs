using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// ゲーム開始時の「3 → 2 → 1 → スタート！」を画面の中央に出すクラス
/// ※このスクリプトは常に表示されているオブジェクトに付け、出し入れするのは _panelRoot だけにする
/// ※止まった状態から再開するのは GameFlowManager の役目。このクラスは表示と音だけを担当する
/// </summary>
public class StartCountdownView : MonoBehaviour
{
    [Header("表示")]
    [Tooltip("帯と文字をまとめた親オブジェクト（普段は非表示にしておく）")]
    [SerializeField] private GameObject _panelRoot;
    [Tooltip("パネル全体の透明度を変える CanvasGroup（_panelRoot に付ける）")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [Tooltip("数字と「スタート！」を表示する文字")]
    [SerializeField] private TMP_Text _label;

    [Header("時間（秒）")]
    [Tooltip("カウントダウンが始まる前の待ち時間（画面が黒から戻るのを待つ）")]
    [SerializeField] private float _startDelay = 0.5f;
    [Tooltip("数字（3・2・1）を 1 つ出しておく時間")]
    [SerializeField] private float _stepSeconds = 0.75f;
    [Tooltip("「スタート！」を出しておく時間")]
    [SerializeField] private float _startSeconds = 0.45f;
    [Tooltip("文字がポンと弾んで出てくる時間")]
    [SerializeField] private float _popSeconds = 0.3f;
    [Tooltip("最後に文字が消えていく時間")]
    [SerializeField] private float _hideSeconds = 0.2f;

    [Header("文字")]
    [Tooltip("数えはじめの数字（3 なら 3 → 2 → 1）")]
    [SerializeField] private int _countFrom = 3;
    [Tooltip("開始の合図に出す文字")]
    [SerializeField] private string _startText = "スタート！";
    [Tooltip("数字の色")]
    [SerializeField] private Color _numberColor = Color.white;
    [Tooltip("「スタート！」の色")]
    [SerializeField] private Color _startColor = new Color(1f, 0.85f, 0.2f, 1f);
    [Tooltip("文字が出るとき、最初に何倍の大きさから縮んでくるか")]
    [SerializeField] private float _popStartScale = 2f;

    [Header("参照（空なら自動で探す）")]
    [Tooltip("カウント音・スタート音を鳴らす GameAudioController")]
    [SerializeField] private GameAudioController _audio;

    /// <summary>いま動いているカウントダウンの Coroutine（動いていなければ null）</summary>
    private Coroutine _routine;

    private void Awake()
    {
        HidePanel();
    }

    private void OnDisable()
    {
        // 途中で無効になったら、表示だけ片づける
        if (_routine != null)
        {
            StopCoroutine(_routine);
            _routine = null;
        }

        KillTweens();
        HidePanel();
    }

    /// <summary>
    /// カウントダウンを始める
    /// withNumbers が true なら「3 → 2 → 1 → スタート！」、false なら「スタート！」だけを出す
    /// onGo は「スタート！」を出した瞬間に 1 回だけ呼ばれる（ここでゲームを動かし始める）
    /// ※表示できない状態のときは、待たずにすぐ onGo を呼ぶ（ゲームが止まったままにならないように）
    /// </summary>
    public void Play(bool withNumbers, Action onGo)
    {
        if (!isActiveAndEnabled || _panelRoot == null || _label == null || _canvasGroup == null)
        {
            if (onGo != null)
            {
                onGo();
            }

            return;
        }

        EnsureSceneAudio();

        if (_routine != null)
        {
            StopCoroutine(_routine);
        }

        _routine = StartCoroutine(CountdownRoutine(withNumbers, onGo));
    }

    /// <summary>
    /// 自分と同じシーンにある GameAudioController を探す
    /// ※Attacca のシーン切替では前シーンの GameAudioController が一瞬残るため、
    /// 　FindFirstObjectByType だと前シーンのものを掴んで無音になるのを防ぐ
    /// </summary>
    private void EnsureSceneAudio()
    {
        if (_audio != null && _audio.gameObject.scene == gameObject.scene)
        {
            return;
        }

        _audio = null;
        foreach (GameAudioController candidate in FindObjectsByType<GameAudioController>(FindObjectsSortMode.None))
        {
            if (candidate != null && candidate.gameObject.scene == gameObject.scene)
            {
                _audio = candidate;
                return;
            }
        }
    }

    /// <summary>
    /// カウントダウン本体。ポーズ中でも進むよう、時間は止まらない WaitForSecondsRealtime で数える
    /// </summary>
    private IEnumerator CountdownRoutine(bool withNumbers, Action onGo)
    {
        _panelRoot.SetActive(true);
        _canvasGroup.alpha = 0f;

        if (withNumbers)
        {
            yield return new WaitForSecondsRealtime(_startDelay);

            for (int number = _countFrom; number >= 1; number--)
            {
                PopIn(number.ToString(), _numberColor);
                EnsureSceneAudio();
                if (_audio != null)
                {
                    _audio.PlayCountdownTick();
                }

                yield return new WaitForSecondsRealtime(_stepSeconds);
            }
        }

        // 「スタート！」を出すと同時に、ゲームを動かし始める
        PopIn(_startText, _startColor);
        EnsureSceneAudio();
        if (_audio != null)
        {
            _audio.PlayStartSe();
        }

        if (onGo != null)
        {
            onGo();
        }

        yield return new WaitForSecondsRealtime(_startSeconds);

        // 文字をすっと消して片づける
        _canvasGroup.DOKill();
        _canvasGroup.DOFade(0f, _hideSeconds).SetUpdate(true);
        yield return new WaitForSecondsRealtime(_hideSeconds);

        HidePanel();
        _routine = null;
    }

    /// <summary>
    /// 文字を大きい状態から縮ませながら、ポンと弾むように出す
    /// </summary>
    private void PopIn(string text, Color color)
    {
        _label.text = text;
        _label.color = color;

        KillTweens();
        RectTransform labelRect = _label.rectTransform;
        labelRect.localScale = Vector3.one * _popStartScale;
        _canvasGroup.alpha = 0f;

        // 透明から現れる動きと、縮みながら少し跳ねる動きを同時に（ポーズ中でも動くよう SetUpdate(true)）
        _canvasGroup.DOFade(1f, _popSeconds * 0.5f).SetUpdate(true);
        labelRect.DOScale(1f, _popSeconds).SetEase(Ease.OutBack).SetUpdate(true);
    }

    /// <summary>
    /// 動いている Tween を止める
    /// </summary>
    private void KillTweens()
    {
        if (_canvasGroup != null)
        {
            _canvasGroup.DOKill();
        }

        if (_label != null)
        {
            _label.rectTransform.DOKill();
        }
    }

    /// <summary>
    /// パネルを隠す
    /// </summary>
    private void HidePanel()
    {
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(false);
        }
    }
}
