using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// ボタンにマウスカーソルを乗せたとき、DOTween でふわっと少し大きくするクラス
/// ・ポーズ中やショップ中でも動くよう SetUpdate(true) で再生する
/// ・押せないボタン（interactable == false）には反応しない
/// ・パネルが閉じて非表示になったら元の大きさに戻す
/// </summary>
public class UiButtonHoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Tooltip("カーソルを乗せたときの拡大率（1.08 = 8% 大きくなる）")]
    [SerializeField] private float _hoverScale = 1.08f;
    [Tooltip("押し込んだときの縮小率（0.96 = 4% 小さくなる）")]
    [SerializeField] private float _pressScale = 0.96f;
    [Tooltip("拡大・縮小にかける秒数")]
    [SerializeField] private float _duration = 0.14f;

    /// <summary>このオブジェクトに付いている Button（押せるかどうかの判定に使う）</summary>
    private Button _button;
    /// <summary>最初の大きさ（毎回ここを基準に拡大・復元する）</summary>
    private Vector3 _baseScale = Vector3.one;
    /// <summary>いまカーソルがボタンの上にあるか</summary>
    private bool _isHovered = false;

    private void Awake()
    {
        _button = GetComponent<Button>();
        _baseScale = transform.localScale;
    }

    private void OnDisable()
    {
        _isHovered = false;
        transform.DOKill();
        transform.localScale = _baseScale;
    }

    private void OnDestroy()
    {
        transform.DOKill();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _isHovered = true;
        if (!CanAnimate()) return;
        AnimateTo(_hoverScale, Ease.OutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _isHovered = false;
        AnimateTo(1f, Ease.OutQuad);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!CanAnimate()) return;
        AnimateTo(_pressScale, Ease.OutQuad);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!CanAnimate())
        {
            AnimateTo(1f, Ease.OutQuad);
            return;
        }

        AnimateTo(_isHovered ? _hoverScale : 1f, Ease.OutBack);
    }

    /// <summary>
    /// ボタンが押せる状態のときだけ演出する
    /// </summary>
    private bool CanAnimate()
    {
        return _button == null || _button.interactable;
    }

    /// <summary>
    /// 基準の大きさ × scaleRatio へ DOTween でなめらかに変える
    /// </summary>
    private void AnimateTo(float scaleRatio, Ease ease)
    {
        transform.DOKill();
        transform.DOScale(_baseScale * scaleRatio, _duration).SetEase(ease).SetUpdate(true);
    }
}
