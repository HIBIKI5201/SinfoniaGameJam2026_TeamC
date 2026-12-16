using UnityEngine;

public class TestFlowDriver : MonoBehaviour
{
    [SerializeField] private EconomyManager _economyManager;
    [SerializeField] private AmmoData _testBuyAmmo; // Inspectorで FertilizerData を入れる

    private void OnEnable()
    {
        GameEvents.OnMoneyChanged += OnMoneyChanged;
        GameEvents.OnAmmoRefilled += OnAmmoRefilled;
    }

    private void OnDisable()
    {
        GameEvents.OnMoneyChanged -= OnMoneyChanged;
        GameEvents.OnAmmoRefilled -= OnAmmoRefilled;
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

    private void OnMoneyChanged(int totalShipment, int wallet)
    {
        Debug.Log($"[Event受信] 累計出荷額: {totalShipment} / 所持金: {wallet}");
    }

    private void OnAmmoRefilled(AmmoType type, int amount)
    {
        Debug.Log($"[Event受信] 弾補充: {type} +{amount}");
    }
}
