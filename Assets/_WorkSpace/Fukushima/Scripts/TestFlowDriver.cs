using UnityEngine;

public class TestFlowDriver : MonoBehaviour
{
    [SerializeField] private EconomyManager _economyManager;
    [SerializeField] private AmmoData _testBuyAmmo; // Inspectorで FertilizerData を入れる

    private void OnEnable()
    {
        GameEvents.OnMoneyChanged += OnMoneyChanged;
        GameEvents.OnAmmoRefilled += OnAmmoRefilled;
        // OnEnable() に2行追加
        GameEvents.OnLapChanged += OnLapChanged;
        GameEvents.OnLapSummaryReady += OnLapSummaryReady;
    }

    private void OnDisable()
    {
        GameEvents.OnMoneyChanged -= OnMoneyChanged;
        GameEvents.OnAmmoRefilled -= OnAmmoRefilled;
        // OnDisable() に2行追加
        GameEvents.OnLapChanged -= OnLapChanged;
        GameEvents.OnLapSummaryReady -= OnLapSummaryReady;
    }

    // 収穫ボタンの OnClick に繋ぐ
    public void OnClickTestHarvest()
    {
        GameEvents.RaiseCropHarvested(500, Vector3.zero);
    }

    // 購入ボタンの OnClick に繋ぐ
    public void OnClickTestBuy()
    {
        bool ok = _economyManager.TryBuyAmmo(_testBuyAmmo);
        Debug.Log($"[Test] 購入結果: {(ok ? "成功！" : "失敗（お金不足など）")}");
    }

    // 仮ボタンから呼ぶメソッド3つ追加
    public void OnClickTestGoal()
    {
        GameEvents.RaiseLapGoalReached();
    }

    public void OnClickTestNextLap()
    {
        GameEvents.RaiseNextLapRequested();
    }

    public void OnClickTestDead()
    {
        GameEvents.RaisePlayerDead();
    }

    private void OnMoneyChanged(int totalShipment, int wallet)
    {
        Debug.Log($"[Event受信] 累計出荷額: {totalShipment} / 所持金: {wallet}");
    }

    private void OnAmmoRefilled(AmmoType type, int amount)
    {
        Debug.Log($"[Event受信] 弾補充: {type} +{amount}");
    }

    // 受信ログ2つ追加
    private void OnLapChanged(int currentLap, int maxLap)
    {
        Debug.Log($"[Event受信] 周回スタート: Lap {currentLap} / {maxLap}");
    }

    private void OnLapSummaryReady(int lap, int escapedPests, int damagedPlots)
    {
        Debug.Log($"[Event受信] Lap {lap} 終了リザルト: 逃げられた害獣 {escapedPests}体 / 被害畑 {damagedPlots}マス（ショップ表示タイミング！）");
    }
}
