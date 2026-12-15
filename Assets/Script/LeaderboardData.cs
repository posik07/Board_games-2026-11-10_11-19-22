using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class ScoreEntry
{
    public string name;
    public int score;
    public float time;      // секунды игры
    public int goodHits;
    public int badHits;
    public bool won;
}

[Serializable]
public class ScoreList
{
    public List<ScoreEntry> entries = new List<ScoreEntry>();
}

public static class LeaderboardData
{
    public const string Circus = "Circus";
    public const string Mahjong = "Mahjong";
    public const int MaxEntries = 10;

    static string KeyFor(string game) => game + "_Leaderboard";

    public static List<ScoreEntry> Load(string game = Circus)
    {
        string key = KeyFor(game);
        if (!PlayerPrefs.HasKey(key)) return new List<ScoreEntry>();
        try
        {
            ScoreList list = JsonUtility.FromJson<ScoreList>(PlayerPrefs.GetString(key));
            if (list != null && list.entries != null) return list.entries;
        }
        catch (Exception e) { Debug.LogWarning("Leaderboard: " + e.Message); }
        return new List<ScoreEntry>();
    }

    // Очки Circus: за продвижение + хорошие клетки - плохие клетки + бонус победителю (быстрее = больше)
    public static int CalcScore(PlayerData p, bool won, float time)
    {
        int s = p.tileIndex * 10 + p.goodHits * 25 - p.badHits * 20;
        if (won) s += 200 + Mathf.Max(0, 300 - Mathf.RoundToInt(time));
        return Mathf.Max(0, s);
    }

    // Вызывается в конце партии: записывает результаты ВСЕХ игроков.
    // Для Mahjong очки уже посчитаны в игре (p.score), для Circus считаются здесь.
    public static void SaveGame(List<PlayerData> players, PlayerData winner, float time, string game = Circus)
    {
        List<ScoreEntry> all = Load(game);

        foreach (PlayerData p in players)
        {
            bool won = (p == winner);
            if (game == Circus) p.score = CalcScore(p, won, time);

            all.Add(new ScoreEntry
            {
                name = p.name,
                score = p.score,
                time = time,
                goodHits = p.goodHits,
                badHits = p.badHits,
                won = won
            });
        }

        all.Sort((a, b) =>
        {
            int c = b.score.CompareTo(a.score);
            return c != 0 ? c : a.time.CompareTo(b.time);
        });
        if (all.Count > MaxEntries) all.RemoveRange(MaxEntries, all.Count - MaxEntries);

        ScoreList wrap = new ScoreList { entries = all };
        PlayerPrefs.SetString(KeyFor(game), JsonUtility.ToJson(wrap));
        PlayerPrefs.Save();
        Debug.Log("Leaderboard (" + game + "): saved, total entries = " + all.Count);
    }

    public static void Clear(string game = Circus)
    {
        PlayerPrefs.DeleteKey(KeyFor(game));
        PlayerPrefs.Save();
    }

    public static string FormatTime(float t)
    {
        int s = Mathf.RoundToInt(t);
        return (s / 60).ToString("00") + ":" + (s % 60).ToString("00");
    }
}

// Рисует строки таблицы кодом, поэтому ничего не нужно собирать руками в сцене
public static class LeaderboardUI
{
    public static TMP_Text MakeText(Transform parent, string text, float size,
        TextAlignmentOptions align, Color color, TMP_FontAsset font)
    {
        GameObject go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        TextMeshProUGUI t = go.AddComponent<TextMeshProUGUI>();
        if (font != null) t.font = font;
        t.text = text;
        t.fontSize = size;
        t.alignment = align;
        t.color = color;
        t.raycastTarget = false;
        return t;
    }

    static void Anchor(RectTransform rt, float x0, float x1)
    {
        rt.anchorMin = new Vector2(x0, 0f);
        rt.anchorMax = new Vector2(x1, 1f);
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    public static void BuildRows(RectTransform container, List<ScoreEntry> list, int maxRows, TMP_FontAsset font)
    {
        for (int i = container.childCount - 1; i >= 0; i--)
            UnityEngine.Object.Destroy(container.GetChild(i).gameObject);

        if (list.Count == 0)
        {
            TMP_Text empty = MakeText(container, "No results yet", 36,
                TextAlignmentOptions.Center, Color.white, font);
            empty.gameObject.AddComponent<LayoutElement>().preferredHeight = 80;
            return;
        }

        int rows = Mathf.Min(maxRows, list.Count);
        for (int i = 0; i < rows; i++)
        {
            ScoreEntry e = list[i];

            GameObject row = new GameObject("Row_" + (i + 1), typeof(RectTransform), typeof(Image));
            row.transform.SetParent(container, false);
            row.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.35f);
            row.GetComponent<Image>().raycastTarget = false;
            row.AddComponent<LayoutElement>().preferredHeight = 62;

            Color c = i == 0 ? new Color(1f, 0.85f, 0.25f) : Color.white;

            TMP_Text n = MakeText(row.transform, (i + 1) + ".  " + e.name, 34,
                TextAlignmentOptions.MidlineLeft, c, font);
            Anchor(n.rectTransform, 0.03f, 0.58f);

            TMP_Text p = MakeText(row.transform, e.score + " P", 34,
                TextAlignmentOptions.Midline, c, font);
            Anchor(p.rectTransform, 0.58f, 0.80f);

            TMP_Text t = MakeText(row.transform, LeaderboardData.FormatTime(e.time), 34,
                TextAlignmentOptions.MidlineRight, c, font);
            Anchor(t.rectTransform, 0.80f, 0.97f);
        }
    }
}
