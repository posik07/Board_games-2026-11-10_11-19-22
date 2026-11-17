using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("Звук")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Песни")]
    [SerializeField] private TMP_Text trackNameText;

    [Header("Графика")]
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private Toggle fullscreenToggle;

    [Header("Сцены")]
    [SerializeField] private string mainMenuScene = "MainMenu";
    [SerializeField] private SceneChangerScript sceneChanger;

    private List<Resolution> resolutions = new List<Resolution>();

    void Start()
    {
        // Громкость
        if (MusicPlaylist.Instance != null)
            musicSlider.SetValueWithoutNotify(MusicPlaylist.Instance.Volume);
        if (SoundEffectsScript.Instance != null)
            sfxSlider.SetValueWithoutNotify(SoundEffectsScript.Instance.Volume);

        SetupResolutions();
        SetupQuality();
        fullscreenToggle.SetIsOnWithoutNotify(Screen.fullScreen);
    }

    void Update()
    {
        if (MusicPlaylist.Instance == null) return;

        if (Input.GetKeyDown(KeyCode.Tab))
            NextTrack();

        trackNameText.text = MusicPlaylist.Instance.CurrentTrackName;
    }

    // ---------- Громкость ----------
    public void SetMusicVolume(float value)
    {
        if (MusicPlaylist.Instance != null)
            MusicPlaylist.Instance.SetVolume(value);
    }

    public void SetSFXVolume(float value)
    {
        if (SoundEffectsScript.Instance != null)
            SoundEffectsScript.Instance.SetVolume(value);
    }

    // ---------- Песни ----------
    public void NextTrack()
    {
        if (MusicPlaylist.Instance != null) MusicPlaylist.Instance.NextTrack();
    }

    public void PreviousTrack()
    {
        if (MusicPlaylist.Instance != null) MusicPlaylist.Instance.PreviousTrack();
    }

    // ---------- Звуки кнопок ----------
    public void Hover() { if (SoundEffectsScript.Instance != null) SoundEffectsScript.Instance.Hover(); }
    public void Click() { if (SoundEffectsScript.Instance != null) SoundEffectsScript.Instance.Click(); }

    // ---------- Пункт 4: разрешение ----------
    private void SetupResolutions()
    {
        resolutionDropdown.ClearOptions();
        resolutions.Clear();

        var options = new List<string>();
        var seen = new HashSet<string>();
        int currentIndex = 0;

        foreach (Resolution r in Screen.resolutions)
        {
            string label = r.width + " x " + r.height;
            if (!seen.Add(label)) continue; // пропускаем дубли с разной частотой

            resolutions.Add(r);
            options.Add(label);

            if (r.width == Screen.width && r.height == Screen.height)
                currentIndex = resolutions.Count - 1;
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.SetValueWithoutNotify(currentIndex);
        resolutionDropdown.RefreshShownValue();
    }

    public void SetResolution(int index)
    {
        if (index < 0 || index >= resolutions.Count) return;

        Resolution r = resolutions[index];
        Screen.SetResolution(r.width, r.height, Screen.fullScreen);
        PlayerPrefs.SetInt("ResWidth", r.width);
        PlayerPrefs.SetInt("ResHeight", r.height);
    }

    // ---------- Пункт 5: качество ----------
    private void SetupQuality()
    {
        qualityDropdown.ClearOptions();
        qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        qualityDropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        qualityDropdown.RefreshShownValue();
    }

    public void SetQuality(int index)
    {
        QualitySettings.SetQualityLevel(index);
        PlayerPrefs.SetInt("Quality", index);
    }

    // ---------- Пункт 6: своя функция ----------
    public void SetFullscreen(bool isFull)
    {
        Screen.fullScreen = isFull;
        PlayerPrefs.SetInt("Fullscreen", isFull ? 1 : 0);
    }

    public void ResetToDefaults()
    {
        // Громкость
        musicSlider.value = 0.8f;   // вызовет SetMusicVolume через событие слайдера
        sfxSlider.value = 0.8f;

        // Качество: самое высокое
        int best = QualitySettings.names.Length - 1;
        qualityDropdown.value = best;

        // Разрешение: самое большое из списка
        resolutionDropdown.value = resolutions.Count - 1;

        // Полный экран
        fullscreenToggle.isOn = true;
    }

    // ---------- Пункт 7: назад ----------
    public void BackToMainMenu()
    {
        PlayerPrefs.Save();

        if (sceneChanger != null)
            sceneChanger.GoToMenu();                  
        else
            SceneManager.LoadScene(mainMenuScene);    
    }
}