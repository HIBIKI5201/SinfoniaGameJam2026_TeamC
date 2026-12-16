using UnityEngine;

[CreateAssetMenu(fileName = "AmmoData", menuName = "TeamC/Ammo Data")]
public class AmmoData : ScriptableObject
{
    [Header("基本情報（識別・UI表示）")]
    public AmmoType ammoType;
    public string displayName;
    public Color themeColor = Color.white;

    [Header("弾数・発射・リロード")]
    public bool isInfiniteAmmo = false;    // true なら弾が減らない（UIは ∞ 表示）
    public bool canReload = true;          // false なら [R] リロード不可（ショップ購入限定など）
    public int maxAmmo = 10;               // 最大所持数（isInfiniteAmmo が true なら未使用）
    public int initialAmmo = 10;           // プレイ開始時の初期弾数
    public float cooldownSeconds = 0.25f;  // 次の1発を撃てるまでの待ち時間（秒）
    public float reloadSeconds = 1.2f;     // リロードにかかる時間（秒）

    [Header("効果（畑・害獣）")]
    public int growthPower = 1;            // 畑を成長させる段階数（種:0 / 水:1 / 肥料:2）
    public int baseDamage = 1;             // 害獣への基本ダメージ

    [Header("ショップ購入")]
    public bool canBuyInShop = false;      // ショップで購入できるか（肥料のみ true など）
    public int shopPrice = 300;            // 購入価格（所持金から消費）
    public int shopRefillAmount = 5;       // 1回の購入で補充される弾数
}
