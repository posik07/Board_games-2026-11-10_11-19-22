using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine;

public class SceneChangerScript : MonoBehaviour
{
    public void ExitGame()
    {
        StartCoroutine(Exit());
    }

    public void GoToSettings()
    {
        SceneManager.LoadScene("SettingScene");
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    IEnumerator Exit()
    {
        yield return new WaitForSeconds(0.5f);

        if(UnityEditor.EditorApplication.isPlaying)
            UnityEditor.EditorApplication.isPlaying = false;
        else
            Application.Quit();
    }
}


