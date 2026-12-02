using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerData
{
    public string name;
    public int characterIndex;
    public bool isHuman;
    public int score;      // для лидерборда
    public int tileIndex;  // позиция на поле
    public int goodHits;   // сколько раз попал на «хорошую» клетку
    public int badHits;    // «неудачные» ходы (для лидерборда)
}

public static class GameSession
{
    public const int MinPlayers = 2;
    public const int MaxPlayers = 6;

    public static List<PlayerData> players = new List<PlayerData>();
    public static string winnerName = "";
    public static float playTime = 0f;

    // Используется меню: все игроки выбраны вручную
    public static void SetPlayers(List<PlayerData> list)
    {
        players = new List<PlayerData>(list);
        foreach (var p in players)
        {
            p.tileIndex = 0;
            p.score = 0;
            p.goodHits = 0;
            p.badHits = 0;
            p.isHuman = true;
        }
        winnerName = "";
        playTime = 0f;
    }

    // Запасной вариант: тест Circus напрямую из редактора
    public static void CreatePlayers(string humanName, int humanCharacter,
                                     int playerCount, int characterTypes)
    {
        players.Clear();
        winnerName = "";
        playTime = 0f;
        playerCount = Mathf.Clamp(playerCount, MinPlayers, MaxPlayers);

        players.Add(new PlayerData
        {
            name = humanName,
            characterIndex = humanCharacter,
            isHuman = true
        });

        List<int> freeCharacters = new List<int>();
        for (int i = 0; i < characterTypes; i++)
            if (i != humanCharacter) freeCharacters.Add(i);
        Shuffle(freeCharacters);

        List<string> names = LoadNames();
        names.RemoveAll(n => n == humanName);
        Shuffle(names);

        for (int i = 0; i < playerCount - 1; i++)
        {
            players.Add(new PlayerData
            {
                name = i < names.Count ? names[i] : "Bot " + (i + 1),
                characterIndex = i < freeCharacters.Count
                    ? freeCharacters[i]
                    : Random.Range(0, characterTypes),
                isHuman = true
            });
        }
    }

    static List<string> LoadNames()
    {
        TextAsset ta = Resources.Load<TextAsset>("playernames");
        if (ta == null) return new List<string>();
        return new List<string>(ta.text.Split(new[] { '\r', '\n' },
            System.StringSplitOptions.RemoveEmptyEntries));
    }

    static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}