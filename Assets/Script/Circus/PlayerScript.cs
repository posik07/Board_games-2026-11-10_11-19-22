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
            Debug.LogError("PlayerScript: playerPrefabs пустой!");
            return;
        }

        if (GameSession.players.Count == 0)
            GameSession.CreatePlayers("Player", 0, 4, playerPrefabs.Length);

        BoardPath board = FindFirstObjectByType<BoardPath>();
        Debug.Log("PlayerScript: players=" + GameSession.players.Count + ", board found=" + (board != null));

        for (int i = 0; i < GameSession.players.Count; i++)
        {
            PlayerData data = GameSession.players[i];
            try
            {
                Vector3 pos = board != null
                    ? board.GetPlayerPosition(data.tileIndex, i)
                    : spawnPoint.transform.position + spawnOffset * i;

                GameObject go = Instantiate(playerPrefabs[data.characterIndex], pos, Quaternion.identity);
                var nameScript = go.GetComponent<NameScript>();
                if (nameScript != null) nameScript.SetPlayerName(data.name);
                spawnedPlayers.Add(go);
                Debug.Log("PlayerScript: spawned " + data.name + " at " + pos);
            }
            catch (System.Exception e)
            {
                Debug.LogError("PlayerScript: не удалось создать " + data.name + ": " + e);
            }
        }
    }
}