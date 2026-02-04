using UnityEngine;
using UnityEngine.UI;

public class SettingManager : MonoBehaviour
{
    [SerializeField] private GameObject settingPanel;

    [SerializeField] private Button settingButton;
    [SerializeField] private Button musicOn;
    [SerializeField] private Button musicOff;
    [SerializeField] private Button soundOn;
    [SerializeField] private Button soundOff;

    private GameManager gameManager;

    private int isMusic;
    private int isSound;

    void Start()
    {
        gameManager = GetComponent<GameManager>();
        isMusic = PlayerPrefs.GetInt("music");
        isSound = PlayerPrefs.GetInt("sound");

        if (isMusic == 1)
            musicOn.gameObject.SetActive(true);
        else
            musicOff.gameObject.SetActive(true);

        if (isSound == 1)
            soundOn.gameObject.SetActive(true);
        else
            soundOff.gameObject.SetActive(true);
    }

    void Update()
    {

    }

    public void OnClickSettingButton()
    {
        settingPanel.SetActive(true);
        settingButton.gameObject.SetActive(false);
        SoundManager.instance.PlayClickSFX();
    }

    public void OnClickCross()
    {
        settingPanel.SetActive(false);
        settingButton.gameObject.SetActive(true);
        SoundManager.instance.PlayClickSFX();
    }

    public void OnClickMusicOn()
    {
        musicOn.gameObject.SetActive(false);
        musicOff.gameObject.SetActive(true);
        PlayerPrefs.SetInt("music", 0);
        SoundManager.instance.StopBGM();
    }

    public void OnClickMusicOff()
    {
        musicOff.gameObject.SetActive(false);
        musicOn.gameObject.SetActive(true);
        PlayerPrefs.SetInt("music", 1);
        SoundManager.instance.PlayBGM();
    }
    public void OnClickSoundOn()
    {
        soundOn.gameObject.SetActive(false);
        soundOff.gameObject.SetActive(true);
        PlayerPrefs.SetInt("sound", 0);
    }

    public void OnClickSoundOff()
    {
        soundOff.gameObject.SetActive(false);
        soundOn.gameObject.SetActive(true);
        PlayerPrefs.SetInt("sound", 1);
    }

    public void OnClickScoreClear()
    {
        PlayerPrefs.SetInt("highscore", 0);
        gameManager.ShowHomePageData();
    }
}
