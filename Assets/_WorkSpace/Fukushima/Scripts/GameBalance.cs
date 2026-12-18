using UnityEngine;

/// <summary>
/// ゲームバランスの数字をまとめた設定ファイル（ScriptableObject）
/// ※ゲームの動きも画面の文字も、ここの数字を読む。数字を変えれば全部いっしょに変わる
/// ※アセットは Resources/GameBalance.asset に置く（GameBalance.Instance で読める）
/// </summary>
[CreateAssetMenu(fileName = "GameBalance", menuName = "Game/GameBalance")]
public class GameBalance : ScriptableObject
{
    [Tooltip("作物が完全に育つまでに、水を当てる回数（肥料なら1発で育つ）")]
    [SerializeField, Min(1)] private int _waterHitsToGrow = 8;
    [Tooltip("害獣を1体倒したときにもらえる肥料の弾の数")]
    [SerializeField] private int _pestRewardFertilizer = 1;
    [Tooltip("通常モードの周回数")]
    [SerializeField, Min(1)] private int _maxLap = 6;
    [Tooltip("周回間ショップの体力回復で、1回に回復する体力")]
    [SerializeField] private int _healAmount = 1;

    [Header("ショップ：マガジン強化")]
    [Tooltip("種マガジン強化で、マガジンの大きさが増える数（買った分、すぐマガジンにも入る）")]
    [SerializeField, Min(1)] private int _seedMagUpgradeAmount = 10;
    [Tooltip("種マガジン強化の値段（G）")]
    [SerializeField, Min(0)] private int _seedMagUpgradePrice = 300;
    [Tooltip("肥料マガジン強化で、マガジンの大きさが増える数（買った分、すぐマガジンにも入る）")]
    [SerializeField, Min(1)] private int _fertilizerMagUpgradeAmount = 2;
    [Tooltip("肥料マガジン強化の値段（G）")]
    [SerializeField, Min(0)] private int _fertilizerMagUpgradePrice = 600;

    /// <summary>作物が完全に育つまでに水を当てる回数</summary>
    public int WaterHitsToGrow => _waterHitsToGrow;
    /// <summary>害獣を倒したときにもらえる肥料の数</summary>
    public int PestRewardFertilizer => _pestRewardFertilizer;
    /// <summary>通常モードの周回数</summary>
    public int MaxLap => _maxLap;
    /// <summary>ショップの体力回復で回復する量</summary>
    public int HealAmount => _healAmount;
    /// <summary>種マガジン強化で増える数</summary>
    public int SeedMagUpgradeAmount => _seedMagUpgradeAmount;
    /// <summary>種マガジン強化の値段</summary>
    public int SeedMagUpgradePrice => _seedMagUpgradePrice;
    /// <summary>肥料マガジン強化で増える数</summary>
    public int FertilizerMagUpgradeAmount => _fertilizerMagUpgradeAmount;
    /// <summary>肥料マガジン強化の値段</summary>
    public int FertilizerMagUpgradePrice => _fertilizerMagUpgradePrice;

    /// <summary>読み込んだ設定を覚えておく（毎回探さないため）</summary>
    private static GameBalance _instance;

    /// <summary>
    /// 設定を取り出す。見つからないときはエラーを出して、初期値のまま遊べるようにする
    /// </summary>
    public static GameBalance Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = Resources.Load<GameBalance>("GameBalance");
                if (_instance == null)
                {
                    Debug.LogError("[GameBalance] Resources/GameBalance.asset が見つかりません。初期値で動かします");
                    _instance = CreateInstance<GameBalance>();
                }
            }

            return _instance;
        }
    }
}
