
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public string name;
    public int characterIndex;
    public bool isHuman;
    public int score;
    public int tileIndex;
    public int goodHits;
    public int badHits;
}

[Serializable]
public class PlayerDataList
{
    public List<PlayerData> players;
}

public static class GameSession
{
    public const int MinPlayers = 2;
    public const int MaxPlayers = 6;

    private const string SaveKey = "Circus_SelectedPlayers";

    public static List<PlayerData> players = new List<PlayerData>();
    public static string winnerName = "";
    public static float playTime = 0f;

    // Получаем игроков из меню
    public static void SetPlayers(List<PlayerData> list)
    {
        players = new List<PlayerData>();

        foreach (var p in list)
        {
            players.Add(new PlayerData
            {
                name = p.name,
                characterIndex = p.characterIndex,
                isHuman = p.isHuman,
                tileIndex = 0,
                score = 0,
                goodHits = 0,
                badHits = 0
            });
        }

        winnerName = "";
        playTime = 0f;
    }

    // Сохраняем ВСЕХ выбранных игроков
    public static void SavePlayers()
    {
        PlayerDataList data = new PlayerDataList();
        data.players = players;

        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();

        Debug.Log("GameSession: saved " + players.Count + " players");
    }

    // Восстанавливаем игроков в Circus
    public static bool LoadPlayers()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
        {
            // игроки уже лежат в памяти (их выставил SetPlayers в меню)
            if (players != null && players.Count >= MinPlayers)
            {
                Debug.Log("GameSession: using players from memory: " + players.Count);
                return true;
            }
            Debug.LogWarning("GameSession: no saved players");
            return false;
        }

        string json = PlayerPrefs.GetString(SaveKey);

        PlayerDataList data = JsonUtility.FromJson<PlayerDataList>(json);

        if (data == null || data.players == null || data.players.Count == 0)
        {
            Debug.LogError("GameSession: saved player data is invalid!");
            return false;
        }

        players = data.players;

        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();

        Debug.Log("GameSession: loaded " + players.Count + " players");

        return true;
    }

    // Запасной вариант для отдельного запуска Circus
    public static void CreatePlayers(
        string humanName,
        int humanCharacter,
        int playerCount,
        int characterTypes)
    {
        players.Clear();
        winnerName = "";
        playTime = 0f;

        playerCount = Mathf.Clamp(playerCount, MinPlayers, MaxPlayers);

        if (characterTypes <= 0)
        {
            Debug.LogError("GameSession: no character prefabs!");
            return;
        }

        humanCharacter = Mathf.Clamp(humanCharacter, 0, characterTypes - 1);

        players.Add(new PlayerData
        {
            name = humanName,
            characterIndex = humanCharacter,
            isHuman = true
        });

        List<int> freeCharacters = new List<int>();

        for (int i = 0; i < characterTypes; i++)
        {
            if (i != humanCharacter)
                freeCharacters.Add(i);
        }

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
                    : UnityEngine.Random.Range(0, characterTypes),

                isHuman = false
            });
        }
    }

    // Игрок из меню + боты на остальные места (боты получают свободных персонажей)
    public static List<PlayerData> BuildWithBots(PlayerData human, int total, int characterTypes)
    {
        total = Mathf.Clamp(total, MinPlayers, MaxPlayers);
        human.isHuman = true;

        List<PlayerData> result = new List<PlayerData> { human };

        List<int> free = new List<int>();
        for (int i = 0; i < characterTypes; i++)
            if (i != human.characterIndex) free.Add(i);
        Shuffle(free);

        List<string> names = LoadNames();
        names.RemoveAll(n => n.Trim() == human.name);
        Shuffle(names);

        for (int i = 0; i < total - 1; i++)
        {
            result.Add(new PlayerData
            {
                name = i < names.Count ? names[i].Trim() : "Bot " + (i + 1),
                characterIndex = i < free.Count ? free[i] : UnityEngine.Random.Range(0, characterTypes),
                isHuman = false
            });
        }
        return result;
    }

    static List<string> LoadNames()
    {
        TextAsset ta = Resources.Load<TextAsset>("playernames");

        if (ta == null)
            return new List<string>();

        return new List<string>(
            ta.text.Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries
            )
        );
    }

    static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);

            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
