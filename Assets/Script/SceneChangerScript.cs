using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChangerScript : MonoBehaviour
{
    public SaveLoadScript saveLoadScript;
    public FadeScript fadeScript;
    public float fadeDuration = 0.5f;

    bool isChanging = false;   
    
    IEnumerator LoadSceneWithFade(string sceneName)
    {
        if (isChanging) yield break;
        isChanging = true;

        yield return fadeScript.FadeOut(fadeDuration);
        SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        
    }

    
    public void GoToSettings()
    {
        StartCoroutine(LoadSceneWithFade("SettingScene"));
    }

    public void GoToLeaderBoard()
    {
        StartCoroutine(LoadSceneWithFade("Leaderboard"));
    }

    public void GoToMenu()
    {
        StartCoroutine(LoadSceneWithFade("MainMenu"));
    }

    public void ToMainMenu()
    {
        StartCoroutine(LoadSceneWithFade("MainMenu"));
    }

    public void CloseGame()
    {
        StartCoroutine(Delay("quit", -1, "", -1));
    }

    // Это имя вызывает кнопка EXIT в сцене MainMenu (UnityEvent хранит имя метода как текст)
    public void ExitGame()
    {
        CloseGame();
    }

    
    public IEnumerator Delay(string action, int charIndex, string playerName, int playerCount)
    {
        if (isChanging) yield break;
        isChanging = true;

        if (string.Equals(action, "quit", StringComparison.OrdinalIgnoreCase))
        {
            if (fadeScript != null)
                yield return fadeScript.FadeOut(fadeDuration);
            PlayerPrefs.Save();   // DeleteAll() стирал настройки и лидерборд при выходе

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        else if (string.Equals(action, "play", StringComparison.OrdinalIgnoreCase))
        {
            // Дополнительно сохраняем игроков перед переходом
            GameSession.SavePlayers();

            if (fadeScript != null)
                yield return fadeScript.FadeOut(fadeDuration);

            Debug.Log("Loading Circus...");

            SceneManager.LoadScene("Circus", LoadSceneMode.Single);
        }

        else if (string.Equals(action, "menu", StringComparison.OrdinalIgnoreCase))
        {
            yield return fadeScript.FadeOut(fadeDuration);
            SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
        }
    }
}