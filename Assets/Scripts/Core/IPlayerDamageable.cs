/// <summary>
/// プレイヤーがダメージを受ける窓口
/// </summary>
public interface IPlayerDamageable
{
    /// <summary>
    /// プレイヤーがダメージを受けた際の処理を記述
    /// </summary>
    /// <param name="amount"></param>
    void TakeDamage(int amount);
}
