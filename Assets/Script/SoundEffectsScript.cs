using UnityEngine;

public class SoundEffectsScript : MonoBehaviour
{
    public static SoundEffectsScript Instance { get; private set; }

    public AudioClip[] audioClips;
    public AudioSource effectsSource;

    public float Volume => effectsSource != null ? effectsSource.volume : 0.8f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (effectsSource == null)
            effectsSource = GetComponent<AudioSource>();

        effectsSource.volume = PlayerPrefs.GetFloat("SFXVolume", 0.8f);
    }

    public void Hover() { Play(0); }
    public void Click() { Play(1); }
    public void OnDice() { Play(2); }

    public void Play(int clipIndex)
    {
        if (effectsSource == null) return;
        if (clipIndex < 0 || clipIndex >= audioClips.Length) return;

        effectsSource.PlayOneShot(audioClips[clipIndex]);
    }

    public void SetVolume(float value)
    {
        effectsSource.volume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}