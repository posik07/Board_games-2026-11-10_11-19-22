using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MusicPlaylist : MonoBehaviour
{
    [SerializeField] private AudioClip[] tracks;

    private AudioSource source;
    private int index = 0;

    void Awake()
    {
        source = GetComponent<AudioSource>();
        source.loop = false;
    }

    void Start()
    {
        if (tracks.Length == 0) return;
        PlayCurrent();
    }

    void Update()
    {
        // Когда трек закончился, включаем следующий по кругу
        if (!source.isPlaying)
        {
            index = (index + 1) % tracks.Length;
            PlayCurrent();
        }
    }

    void PlayCurrent()
    {
        source.clip = tracks[index];
        source.Play();
    }
}