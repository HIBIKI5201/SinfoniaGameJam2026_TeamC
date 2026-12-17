/// <summary>GameScene から ResultScene へプレイ結果を受け渡す静的データ</summary>
public static class GameResultData
{
    /// <summary>最終累計出荷額（スコア）</summary>
    public static int FinalShipmentScore { get; private set; }
    /// <summary>4周完走クリアしたか（falseならHP0途中終了）</summary>
    public static bool IsCleared { get; private set; }
    /// <summary>到達した周回数</summary>
    public static int ReachedLap { get; private set; }

    /// <summary>
    /// ゲーム終了時に結果を保存する
    /// </summary>
    /// <param name="finalScore"></param>
    /// <param name="isCleared"></param>
    /// <param name="reachedLap"></param>
    public static void SetResult(int finalScore, bool isCleared, int reachedLap)
    {
        FinalShipmentScore = finalScore;
        IsCleared = isCleared;
        ReachedLap = reachedLap;
    }

    /// <summary>
    /// 新規プレイ・リトライ開始時にリセットする
    /// </summary>
    public static void Reset()
    {
        FinalShipmentScore = 0;
        IsCleared = false;
        ReachedLap = 1;
    }
}
