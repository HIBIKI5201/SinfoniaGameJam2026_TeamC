using TMPro;
using UnityEngine;

/// <summary>
/// 画面上部の HUD（HP・周回・累計出荷額・所持金）を表示するクラス
/// </summary>
public class TopHudView : MonoBehaviour
{
    [Header("HP")]
    [Tooltip("HP の数値を表示するテキスト")]
    [SerializeField] private TMP_Text _hpText;
    [Tooltip("HP の区切りゲージ（最大 HP の数だけ四角を並べる）")]
    [SerializeField] private SegmentGaugeView _hpGauge;

    [Header("周回")]
    [Tooltip("周回数（周回 1 / 6）を表示するテキスト")]
    [SerializeField] private TMP_Text _lapText;
    [Tooltip("周回の区切りゲージ（最大周回の数だけ四角を並べる）")]
    [SerializeField] private SegmentGaugeView _lapGauge;
    [Tooltip("エンドレス（最大周回なし）のときに並べる四角の数。全部塗る")]
    [SerializeField] private int _endlessCellCount = 6;

    [Header("お金")]
    [Tooltip("累計出荷額（スコア）を表示するテキスト")]
    [SerializeField] private TMP_Text _scoreText;
    [Tooltip("所持金を表示するテキスト")]
    [SerializeField] private TMP_Text _walletText;

    private void OnEnable()
    {
        GameEvents.OnPlayerHpChanged += HandlePlayerHpChanged;
        GameEvents.OnLapChanged += HandleLapChanged;
        GameEvents.OnMoneyChanged += HandleMoneyChanged;
    }

    private void OnDisable()
    {
        GameEvents.OnPlayerHpChanged -= HandlePlayerHpChanged;
        GameEvents.OnLapChanged -= HandleLapChanged;
        GameEvents.OnMoneyChanged -= HandleMoneyChanged;
    }

    /// <summary>
    /// HP が変わったときに数値とバーを更新する
    /// </summary>
    private void HandlePlayerHpChanged(int currentHp, int maxHp)
    {
        if (_hpText != null)
        {
            _hpText.text = $"体力 {currentHp} / {maxHp}";
        }

        if (_hpGauge != null)
        {
            // 最大 HP の数だけ四角を並べ、今の HP の数だけ塗る
            _hpGauge.SetCellCount(maxHp);
            _hpGauge.SetFilledCount(currentHp);
        }
    }

    /// <summary>
    /// 周回が変わったときに数値とバーを更新する
    /// </summary>
    private void HandleLapChanged(int currentLap, int maxLap)
    {
        if (_lapText != null)
        {
            // maxLap が 0 以下ならエンドレスモード
            _lapText.text = maxLap > 0 ? $"周回 {currentLap} / {maxLap}" : $"周回 {currentLap}（無限）";
        }

        if (_lapGauge != null)
        {
            if (maxLap > 0)
            {
                // 最大周回の数だけ四角を並べ、今の周回の数だけ塗る
                _lapGauge.SetCellCount(maxLap);
                _lapGauge.SetFilledCount(currentLap);
            }
            else
            {
                // エンドレスは終わりがないので、決まった数の四角を全部塗る
                _lapGauge.SetCellCount(_endlessCellCount);
                _lapGauge.SetFilledCount(_endlessCellCount);
            }
        }
    }

    /// <summary>
    /// 累計出荷額・所持金が変わったときにテキストを更新する
    /// </summary>
    private void HandleMoneyChanged(int totalShipmentScore, int walletMoney)
    {
        if (_scoreText != null)
        {
            _scoreText.text = "出荷額 " + UiText.Gold(totalShipmentScore);
        }

        if (_walletText != null)
        {
            _walletText.text = "所持金 " + UiText.Gold(walletMoney);
        }
    }
}
