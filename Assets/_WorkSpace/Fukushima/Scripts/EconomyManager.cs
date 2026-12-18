using UnityEngine;

/// <summary>
/// 所持金を管理するスクリプト（出荷額・所持金）
/// </summary>
public class EconomyManager : MonoBehaviour
{
    /// <summary>累計出荷額</summary>
    private int _totalShipmentScore = 0;
    /// <summary>現在の所持金</summary>
    private int _money = 0;
    // プロパティ
    /// <summary>累計出荷額</summary>

    public int TotalShipmentScore => _totalShipmentScore;
    /// <summary>現在の所持金</summary>

    public int Money => _money;

    // イベントを購読する　
    private void OnEnable()
    {
        GameEvents.OnCropHarvested += GetMoney;   
    }

    // オブジェクトが破棄される際に購読を終える
    private void OnDisable()
    {
        GameEvents.OnCropHarvested -= GetMoney;
    }

    /// <summary>
    /// 作物が収穫された際に所持金と累計出荷額を増やす
    /// </summary>
    /// <param name="getMony"></param>
    /// <param name="pos"></param>
    private void GetMoney(int  getMony, Vector3 pos)
    {
        _totalShipmentScore += getMony;
        _money += getMony;
        // お金が変わった瞬間に通知する
        GameEvents.RaiseMoneyChanged(_totalShipmentScore, _money);
    }

    /// <summary>
    /// ショップで購入するメソッド
    /// </summary>
    /// <param name="ammoData"></param>
    /// <returns></returns>
    public bool TryBuyAmmo(AmmoData ammoData)
    {
        // データがなかったり購入不可のものならリターン
        if(ammoData == null || !ammoData.canBuyInShop) return false;

        // 購入処理
        if(_money < ammoData.shopPrice)
        {
            return false;
        }   // 不足していたら購入不可
        else
        {
            _money -= ammoData.shopPrice;   // 所持金を減らす
            // 通知
            GameEvents.RaiseMoneyChanged(_totalShipmentScore, _money);                  // お金の変動
            GameEvents.RaiseAmmoRefilled(ammoData.ammoType, ammoData.shopRefillAmount); // 弾数の変更
          
        }   // 不足していなければ購入

        return true;
    }

    /// <summary>
    /// 所持金から price を払う（体力回復などに使う）。足りなければ何もせず false を返す
    /// ※累計出荷額（スコア）は減らさない
    /// </summary>
    public bool TrySpendMoney(int price)
    {
        if (price < 0 || _money < price) return false;
        _money -= price;
        GameEvents.RaiseMoneyChanged(_totalShipmentScore, _money);
        return true;
    }

    /// <summary>
    /// リトライ時に所持金を0にするメソッド
    /// </summary>
    public void ResetEconomy()
    {
        // お金を0ヘリセット
        _totalShipmentScore = 0;
        _money = 0;
        // 通知
        GameEvents.RaiseMoneyChanged(_totalShipmentScore, _money);
    }

}
