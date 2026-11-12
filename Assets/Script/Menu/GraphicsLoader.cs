using UnityEngine;

public class GraphicsLoader : MonoBehaviour
{
    void Start()
    {
        if (PlayerPrefs.HasKey("Quality"))
            QualitySettings.SetQualityLevel(PlayerPrefs.GetInt("Quality"));

        bool full = PlayerPrefs.GetInt("Fullscreen", 1) == 1;

        if (PlayerPrefs.HasKey("ResWidth"))
            Screen.SetResolution(PlayerPrefs.GetInt("ResWidth"), PlayerPrefs.GetInt("ResHeight"), full);
        else
            Screen.fullScreen = full;
    }
}