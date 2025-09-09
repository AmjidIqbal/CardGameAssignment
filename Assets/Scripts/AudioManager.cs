using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sound Effects")]
    public AudioClip flipClip;
    public AudioClip matchClip;
    public AudioClip mismatchClip;
    public AudioClip gameOverClip;

    private AudioSource source;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);

        source = gameObject.AddComponent<AudioSource>();
    }

    public void PlayFlip() => source.PlayOneShot(flipClip);
    public void PlayMatch() => source.PlayOneShot(matchClip);
    public void PlayMismatch() => source.PlayOneShot(mismatchClip);
    public void PlayGameOver() => source.PlayOneShot(gameOverClip);
}
