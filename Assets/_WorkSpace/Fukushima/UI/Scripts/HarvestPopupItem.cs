using TMPro;
using UnityEngine;

/// <summary>
/// 収穫ポップアップ1つ分。上に移動しながら薄くなり、時間が来たら自分を消す
/// </summary>
public class HarvestPopupItem : MonoBehaviour
{
    [Tooltip("金額を表示するテキスト")]
    [SerializeField] private TMP_Text _text;
    [Tooltip("上へ移動する速さ（ピクセル / 秒）")]
    [SerializeField] private float _riseSpeed = 120f;
    [Tooltip("表示されている時間（秒）")]
    [SerializeField] private float _lifeTime = 1.2f;

    /// <summary>出てからの経過時間（秒）</summary>
    private float _elapsed = 0f;

    private void Update()
    {
        _elapsed += Time.deltaTime;
        // 上へ移動する
        transform.position += Vector3.up * _riseSpeed * Time.deltaTime;
        // 時間がたつほど透明にする（1 → 0）
        if (_text != null)
        {
            Color color = _text.color;
            color.a = 1f - Mathf.Clamp01(_elapsed / _lifeTime);
            _text.color = color;
        }

        if (_elapsed >= _lifeTime)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 表示する金額を設定する
    /// </summary>
    public void Setup(int rewardAmount)
    {
        if (_text != null)
        {
            _text.text = "+" + UiText.Gold(rewardAmount);
        }
    }

    /// <summary>
    /// 好きな文字と色を設定する（「肥料 +1」など）
    /// </summary>
    public void SetupText(string message, Color color)
    {
        if (_text != null)
        {
            _text.text = message;
            _text.color = color;
        }
    }
}
