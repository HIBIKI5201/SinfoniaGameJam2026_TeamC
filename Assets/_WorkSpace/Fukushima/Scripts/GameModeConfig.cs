/// <summary>
/// 遊ぶモード（通常 / エンドレス）を、シーンをまたいで覚えておくクラス
/// タイトル画面でボタンを押したときにセットし、ゲーム画面・リザルト画面で読む
/// ※static なので、どのシーンからでも GameModeConfig.IsEndlessMode で読み書きできる
/// </summary>
public static class GameModeConfig
{
    /// <summary>通常モードの周回数（数字は GameBalance で決める。リザルト画面の表示などに使う）</summary>
    public static int DefaultMaxLap => GameBalance.Instance.MaxLap;

    /// <summary>エンドレス（無限周回）モードか</summary>
    public static bool IsEndlessMode { get; set; } = false;

    /// <summary>
    /// ゲームオーバーの理由が「植えられる畑がなくなった（畑全滅）」か（false なら体力切れ）
    /// ※リザルト画面で、ゲームオーバーの理由を出し分けるために使う。新しいゲームを始めるときに false へ戻す
    /// </summary>
    public static bool IsAllFieldsRuined { get; set; } = false;

    /// <summary>
    /// 今回のプレイ結果をすでにランキングへ記録したか（二重登録防止。新しいゲーム開始時に false へ戻す）
    /// </summary>
    public static bool HasRecordedRanking { get; set; } = false;
}
