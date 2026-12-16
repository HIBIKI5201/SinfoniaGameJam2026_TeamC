using UnityEngine;

public enum PlotState
{
    Empty,   // 空
    Seeded,  // 種
    Sprout,  // 芽
    Grown    // 成長
}

public class FarmPlot : MonoBehaviour, IBulletTarget
{
    public PlotState PlotState => _plotState;
    private PlotState _plotState = PlotState.Empty;
    private int _amount = 500;

    /// <summary>
    /// 弾ヒット時
    /// </summary>
    /// <param name="ammoType">当たった弾のAmmoType</param>
    public void OnHitByBullet(AmmoType ammoType)
    {
        Debug.Log(ammoType + "になりました");
        Color c = Color.white;

        switch (_plotState)
        {
            case PlotState.Empty when ammoType == AmmoType.Seed:
                c = Color.black;
                _plotState = PlotState.Seeded;
                break;
            case PlotState.Seeded when ammoType == AmmoType.Water:
                c = Color.azure;
                _plotState = PlotState.Sprout;
                break;
            case PlotState.Sprout when ammoType == AmmoType.Fertilizer:
                c = Color.red;
                _plotState = PlotState.Grown;
                break;
            case PlotState.Grown:
                _plotState = PlotState.Empty;
                Debug.Log("収穫:" + _amount + "円利益");
                GameEvents.RaiseCropHarvested(_amount, transform.position);
                break;
        }

        GetComponent<SpriteRenderer>().color = c;
    }
}
