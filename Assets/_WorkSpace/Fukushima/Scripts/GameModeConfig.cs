/// <summary>
/// 遊ぶモード（通常 / エンドレス）を、シーンをまたいで覚えておくクラス
/// タイトル画面でボタンを押したときにセットし、ゲーム画面・リザルト画面で読む
/// ※static なので、どのシーンからでも GameModeConfig.IsEndlessMode で読み書きできる
/// </summary>
public static class GameModeConfig
{
    /// <summary>通常モードの周回数</summary>
    public const int DefaultMaxLap = 6;

    /// <summary>エンドレス（無限周回）モードか</summary>
    public static bool IsEndlessMode { get; set; } = false;
}
