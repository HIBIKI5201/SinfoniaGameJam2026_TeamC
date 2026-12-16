using UnityEngine;

/// <summary>弾種ごとの基本性能・ショップ情報をまとめるデータ（読み取り専用）</summary>
[CreateAssetMenu(fileName = "AmmoData", menuName = "TeamC/Ammo Data")]
public class AmmoData : ScriptableObject
{
    [Header("基本情報（識別・UI表示）")]
    [Tooltip("弾の種類（種・水・肥料）")]
    public AmmoType ammoType;
    [Tooltip("UIなどに表示する日本語名")]
    public string displayName;
    [Tooltip("弾やUIに使うテーマカラー")]
    public Color themeColor = Color.white;

    [Header("弾数・マガジン・リロード（FPS式）")]
    [Tooltip("弾数が完全無制限か（ONなら消費なし・リロード不要・UIは∞表示）")]
    public bool isInfiniteAmmo = false;
    [Tooltip("予備弾だけ無制限か（ONならマガジン撃ち切り後も何度でもリロード可）")]
    public bool isInfiniteReserve = false;
    [Tooltip("1マガジンに装填できる弾数（リロードで最大ここまで装填される）")]
    public int magazineSize = 10;
    [Tooltip("予備として持てる最大弾数（予備無限がONなら未使用）")]
    public int maxReserveAmmo = 30;
    [Tooltip("ゲーム開始時に持っている予備弾数（マガジンは満タン＋予備がこの数で開始）")]
    public int initialReserveAmmo = 0;
    [Tooltip("次の1発を撃てるまでの待ち時間（秒）")]
    public float cooldownSeconds = 0.25f;
    [Tooltip("[R]リロードにかかる時間（秒）")]
    public float reloadSeconds = 1.2f;

    [Header("効果（畑・害獣）")]
    [Tooltip("畑を成長させる段階数（種:0 / 水:1 / 肥料:2）")]
    public int growthPower = 1;
    [Tooltip("害獣に当てたときの基本ダメージ")]
    public int baseDamage = 1;

    [Header("ショップ購入")]
    [Tooltip("周回間ショップで購入できるか")]
    public bool canBuyInShop = false;
    [Tooltip("1回の購入に必要な所持金")]
    public int shopPrice = 300;
    [Tooltip("1回の購入で予備弾に補充される弾数")]
    public int shopRefillAmount = 5;
}
