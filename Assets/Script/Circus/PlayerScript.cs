
using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [Header("Player Settings")]
    public GameObject[] playerPrefabs;
    public GameObject spawnPoint;
    public Vector3 spawnOffset = new Vector3(0.2f, 0.1f, 0.08f);

    [Header("Spawned Players")]
    public List<GameObject> spawnedPlayers = new List<GameObject>();

    private void Start()
    {
        Debug.Log("========== CIRCUS START ==========");

        spawnedPlayers.Clear();

        // Проверяем наличие префабов
        if (playerPrefabs == null || playerPrefabs.Length == 0)
        {
            Debug.LogError("PlayerScript: playerPrefabs is empty!");
            return;
        }

        // Загружаем игроков, выбранных в меню
        bool loaded = GameSession.LoadPlayers();

        Debug.Log("LoadPlayers result: " + loaded);
        Debug.Log("Players after loading: " + GameSession.players.Count);

        // Если сохранения нет, создаём тестовых игроков
        if (!loaded || GameSession.players.Count == 0)
        {
            Debug.Log("PlayerScript: creating default players.");

            GameSession.CreatePlayers(
                "Player",
                0,
                4,
                playerPrefabs.Length
            );
        }

        if (GameSession.players == null || GameSession.players.Count == 0)
        {
            Debug.LogError("PlayerScript: no players available!");
            return;
        }

        Debug.Log("FINAL PLAYER COUNT: " + GameSession.players.Count);

        // Находим игровое поле
        BoardPath board = FindFirstObjectByType<BoardPath>();

        if (board == null)
        {
            Debug.LogError("PlayerScript: BoardPath not found!");
        }

        // Создаём выбранных игроков
        for (int i = 0; i < GameSession.players.Count; i++)
        {
            PlayerData data = GameSession.players[i];

            if (data == null)
            {
                Debug.LogError("PlayerScript: PlayerData is null at index " + i);
                continue;
            }

            // Проверяем индекс персонажа
            if (data.characterIndex < 0 ||
                data.characterIndex >= playerPrefabs.Length)
            {
                Debug.LogError(
                    "PlayerScript: invalid characterIndex for " +
                    data.name + ": " + data.characterIndex
                );

                continue;
            }

            GameObject prefab = playerPrefabs[data.characterIndex];

            if (prefab == null)
            {
                Debug.LogError(
                    "PlayerScript: prefab is missing at index " +
                    data.characterIndex
                );

                continue;
            }

            try
            {
                Vector3 position;

                if (board != null)
                {
                    position = board.GetPlayerPosition(data.tileIndex, i);
                }
                else if (spawnPoint != null)
                {
                    position = spawnPoint.transform.position + spawnOffset * i;
                }
                else
                {
                    position = transform.position + spawnOffset * i;
                }

                GameObject player = Instantiate(
                    prefab,
                    position,
                    Quaternion.identity
                );

                player.name = data.name;

                // Устанавливаем имя над персонажем
                NameScript nameScript = player.GetComponent<NameScript>();

                if (nameScript != null)
                {
                    nameScript.SetPlayerName(data.name);
                }
                else
                {
                    Debug.LogWarning(
                        "PlayerScript: NameScript not found on " + data.name
                    );
                }

                spawnedPlayers.Add(player);

                Debug.Log(
                    "PlayerScript: spawned " + data.name +
                    " | characterIndex = " + data.characterIndex +
                    " | position = " + position
                );
            }
            catch (Exception e)
            {
                Debug.LogError(
                    "PlayerScript: failed to create " +
                    data.name + ": " + e
                );
            }
        }

        Debug.Log("========== SPAWN FINISHED ==========");
        Debug.Log("Expected players: " + GameSession.players.Count);
        Debug.Log("Spawned players: " + spawnedPlayers.Count);
    }
}
