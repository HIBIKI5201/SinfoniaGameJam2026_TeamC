using System.Globalization;

/// <summary>
/// UI に出す文字をそろえるための小さな道具（お金の書き方・弾の日本語名）
/// </summary>
public static class UiText
{
    /// <summary>
    /// お金を「1,500 G」の形にする（PC の言語設定に関係なく 3 桁ごとにカンマを入れる）
    /// </summary>
    public static string Gold(int amount)
    {
        return amount.ToString("N0", CultureInfo.InvariantCulture) + " G";
    }

    /// <summary>
    /// 弾の種類を日本語の名前にする（種 / 水 / 肥料）
    /// </summary>
    public static string AmmoName(AmmoType type)
    {
        if (type == AmmoType.Seed)
        {
            return "種";
        }

        if (type == AmmoType.Water)
        {
            return "水";
        }

        return "肥料";
    }
}
