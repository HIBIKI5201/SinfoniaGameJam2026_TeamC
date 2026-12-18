using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ランキング1件ぶんの記録データ（JSON 化して PlayerPrefs に保存する）
/// </summary>
[System.Serializable]
public struct RankingEntry
{
    public int score;
    public int lap;
    public string rankLetter;
    public bool isCleared;
}

/// <summary>
/// JsonUtility でリストを保存するための入れ物
/// </summary>
[System.Serializable]
public class RankingListData
{
    public List<RankingEntry> entries = new List<RankingEntry>();
}

/// <summary>
/// 通常モード・エンドレスモードそれぞれのローカルランキング（上位5件）を保存・読込するクラス
/// </summary>
public static class RankingStorage
{
    /// <summary>1モードあたり保存する最大件数</summary>
    public const int MaxEntries = 5;

    private const string NormalKey = "TeamC_FieldRuncher_Ranking_Normal";
    private const string EndlessKey = "TeamC_FieldRuncher_Ranking_Endless";

    /// <summary>
    /// 指定モードのランキング一覧を読み込む（スコア降順・同点なら到達周回降順）
    /// </summary>
    public static List<RankingEntry> Load(bool isEndless)
    {
        string key = isEndless ? EndlessKey : NormalKey;
        string json = PlayerPrefs.GetString(key, string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return new List<RankingEntry>();
        }

        RankingListData data = JsonUtility.FromJson<RankingListData>(json);
        if (data == null || data.entries == null)
        {
            return new List<RankingEntry>();
        }

        SortAndTrim(data.entries);
        return data.entries;
    }

    /// <summary>
    /// 今回のプレイ結果をランキングへ登録して保存する
    /// 戻り値：ランクインした順位（0 = 1位 〜 4 = 5位）、圏外なら -1
    /// </summary>
    public static int RecordScore(bool isEndless, int score, int lap, string rankLetter, bool isCleared)
    {
        List<RankingEntry> entries = Load(isEndless);
        RankingEntry newEntry = new RankingEntry
        {
            score = Mathf.Max(0, score),
            lap = Mathf.Max(0, lap),
            rankLetter = string.IsNullOrEmpty(rankLetter) ? "C" : rankLetter,
            isCleared = isCleared
        };

        // 同点・同周回がある場合は新しい記録を同じ順位帯の先頭へ入れて「NEW!」を見やすくする
        int insertIndex = entries.Count;
        for (int i = 0; i < entries.Count; i++)
        {
            if (CompareEntry(newEntry, entries[i]) <= 0)
            {
                insertIndex = i;
                break;
            }
        }

        entries.Insert(insertIndex, newEntry);
        if (entries.Count > MaxEntries)
        {
            entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);
        }

        Save(isEndless, entries);
        return insertIndex < MaxEntries ? insertIndex : -1;
    }

    /// <summary>
    /// 指定モードのランキングを消去する（テスト・リセット用）
    /// </summary>
    public static void Clear(bool isEndless)
    {
        PlayerPrefs.DeleteKey(isEndless ? EndlessKey : NormalKey);
        PlayerPrefs.Save();
    }

    private static void Save(bool isEndless, List<RankingEntry> entries)
    {
        RankingListData data = new RankingListData { entries = entries };
        string key = isEndless ? EndlessKey : NormalKey;
        PlayerPrefs.SetString(key, JsonUtility.ToJson(data));
        PlayerPrefs.Save();
    }

    private static void SortAndTrim(List<RankingEntry> entries)
    {
        entries.Sort(CompareEntry);
        if (entries.Count > MaxEntries)
        {
            entries.RemoveRange(MaxEntries, entries.Count - MaxEntries);
        }
    }

    /// <summary>
    /// スコア降順、同点なら到達周回降順で並べる比較関数
    /// </summary>
    private static int CompareEntry(RankingEntry a, RankingEntry b)
    {
        int scoreCmp = b.score.CompareTo(a.score);
        if (scoreCmp != 0) return scoreCmp;
        return b.lap.CompareTo(a.lap);
    }
}
