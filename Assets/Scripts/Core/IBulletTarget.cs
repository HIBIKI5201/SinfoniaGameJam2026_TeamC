/// <summary>
/// 弾が当たる対象（害獣・畑）が継承するインターフェース
/// </summary>
public interface IBulletTarget
{
    /// <summary>
    /// 弾が当たった際の処理を記述
    /// </summary>
    /// <param name="ammoType"></param>
    void OnHitByBullet(AmmoType ammoType);
}
