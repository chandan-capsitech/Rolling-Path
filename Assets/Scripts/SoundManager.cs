using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;   // For background music
    [SerializeField] private AudioSource sfxSource;   // For sound effects

    [Header("Audio Clips")]
    [SerializeField] private AudioClip bgmClip;
    [SerializeField] private AudioClip coinSfx;
    [SerializeField] private AudioClip gameOverSfx;
    [SerializeField] private AudioClip clickSfx;

    private int isMusic;
    private int isSound;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Persist between scenes
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {

    }
    public void PlayBGM()
    {
        isMusic = PlayerPrefs.GetInt("music");
        if (bgmClip == null || bgmSource == null) return;

        if (isMusic == 1)
        {
            bgmSource.clip = bgmClip;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    public void PauseBGM()
    {
        if (bgmSource != null && bgmSource.isPlaying)
            bgmSource.Pause();
    }
    public void ResumeBGM()
    {
        if (bgmSource != null)
            bgmSource.UnPause();
    }

    public void StopBGM()
    {
        if (bgmSource != null && bgmSource.isPlaying)
            bgmSource.Stop();
    }

    public void PlayCoinSFX()
    {
        isSound = PlayerPrefs.GetInt("sound");
        if (coinSfx != null && sfxSource != null && isSound == 1)
            sfxSource.PlayOneShot(coinSfx);
    }

    public void PlayGameOverSFX()
    {
        isSound = PlayerPrefs.GetInt("sound");
        if (gameOverSfx != null && sfxSource != null && isSound == 1)
            sfxSource.PlayOneShot(gameOverSfx);
    }

    public void PlayClickSFX()
    {
        isSound = PlayerPrefs.GetInt("sound");
        if (clickSfx != null && sfxSource != null && isSound == 1)
            sfxSource.PlayOneShot(clickSfx);
    }
}