using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlaylist : MonoBehaviour
{
    public static MusicPlaylist Instance { get; private set; }

    [SerializeField] private AudioClip[] tracks;

    private AudioSource source;
    private int index = 0;

    public string CurrentTrackName => tracks.Length > 0 ? tracks[index].name : "-";
    public float Volume => source.volume;



    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); // дубликат при возврате в меню
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        source = GetComponent<AudioSource>();
        source.loop = false;
        source.volume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
    }

    void Start()
    {
        if (Instance != this || tracks.Length == 0) return;
        PlayCurrent();
    }

    void Update()
    {
        if (Instance != this || tracks.Length == 0) return;

        if (!source.isPlaying)
            NextTrack();
    }

    public void NextTrack()
    {
        index = (index + 1) % tracks.Length;
        PlayCurrent();
    }

    public void PreviousTrack()
    {
        index = (index - 1 + tracks.Length) % tracks.Length;
        PlayCurrent();
    }

    private void PlayCurrent()
    {
        source.clip = tracks[index];
        source.Play();
    }

    public void SetVolume(float value)
    {
        Debug.Log("Music volume: " + value);
        source.volume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
    }
}