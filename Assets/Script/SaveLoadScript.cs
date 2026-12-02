using UnityEngine;
using System.IO;
using UnityEngine.Windows;

public class SaveLoadScript : MonoBehaviour
{
    public string saveFileName = "playerData.json";

    [System.Serializable]
    public class GameData
    {
        public int characterIndex;
        public string characterName;
        public int playerCount;
    }

    private GameData gameData = new GameData();

    public void SavePlayerData(int characterIndex, string characterName, int playerCount)
    {
        gameData.characterIndex = characterIndex;
        gameData.characterName = characterName;
        gameData.playerCount = playerCount;
        string json = JsonUtility.ToJson(gameData);
        System.IO.File.WriteAllText(Application.persistentDataPath + "/" + saveFileName, json);
        Debug.Log("Player data saved to " +
            Application.persistentDataPath + "/" + saveFileName);
    }

    public void LoadPlayerData()
    {
        string filePath = Application.persistentDataPath + "/" + saveFileName;

        if(System.IO.File.Exists(filePath))
        {
            string json = System.IO.File.ReadAllText(filePath);
            gameData = JsonUtility.FromJson<GameData>(json);
            Debug.Log("Player data loaded from " + filePath);
        }
        else
        {
            Debug.LogWarning("Save file not found at " + filePath);
        }
    }
    
}
