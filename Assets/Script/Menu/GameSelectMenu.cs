using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSelectMenu : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject characterPanel;
    [SerializeField] private GameObject gameSelectPanel;

    [Header("Scene names (must match Build Settings)")]
    [SerializeField] private string circusScene = "Circus";
    [SerializeField] private string mahjongScene = "Mahjong";

    public void OpenGameSelect()
    {
        characterPanel.SetActive(false);
        gameSelectPanel.SetActive(true);
    }

    public void BackToCharacters()
    {
        gameSelectPanel.SetActive(false);
        characterPanel.SetActive(true);
    }

    public void LoadCircus()  => SceneManager.LoadScene(circusScene);
    public void LoadMahjong() => SceneManager.LoadScene(mahjongScene);
}