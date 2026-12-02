using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public GameObject[] playerPrefabs;
    public GameObject spawnPoint;
    public Vector3 spawnOffset = new Vector3(0.2f, 0.1f, 0.08f);

    // понадобится дальше для хода игроков
    public List<GameObject> spawnedPlayers = new List<GameObject>();

    void Start()
    {
        if (playerPrefabs == null || playerPrefabs.Length == 0)
        {
            Debug.LogError("PlayerScript: playerPrefabs пустой! Перетащи 7 префабов из Assets/Prefabs.");
            return;
        }

        if (GameSession.players.Count == 0)
            GameSession.CreatePlayers("Player", 0, 4, playerPrefabs.Length);

        BoardPath board = FindFirstObjectByType<BoardPath>();

        for (int i = 0; i < GameSession.players.Count; i++)
        {
            PlayerData data = GameSession.players[i];
            Vector3 pos = board != null
                ? board.GetPlayerPosition(0, i)
                : spawnPoint.transform.position + spawnOffset * i;

            GameObject go = Instantiate(playerPrefabs[data.characterIndex], pos, Quaternion.identity);
            go.GetComponent<NameScript>().SetPlayerName(data.name);
            spawnedPlayers.Add(go);
        }
    }
}