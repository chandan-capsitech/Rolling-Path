using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject gamePlayPanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject confirmQuit;

    // GamePlay UI
    [SerializeField] private TextMeshProUGUI distanceText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI coinText;

    // GameOver UI
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI finalDistanceText;
    [SerializeField] private TextMeshProUGUI totalTimeSurviveText;
    [SerializeField] private TextMeshProUGUI highScoreText;
    [SerializeField] private TextMeshProUGUI totalCoinText;

    // Play and pause
    [SerializeField] private Button pause;
    [SerializeField] private Button play;

    private PlayerController playerController;

    private float distance;
    private int score = 0;
    private int coinCount = 0;

    private int totalCoins;
    private int highScore;

    public static UIManager instance;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(instance);
        }
    }
    void Start()
    {
        SoundManager.instance.PlayBGM();
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        highScore = PlayerPrefs.GetInt("highscore");
        totalCoins = PlayerPrefs.GetInt("totalcoins");
        StartCoroutine(IncreaseScore());
    }

    void Update()
    {
        ShowDistance();
        ShowScore();
        ShowCoinsCount();
    }

    IEnumerator IncreaseScore()
    {
        yield return new WaitForSeconds(1.0f);
        while (true)
        {
            score++;
            yield return new WaitForSeconds(1.0f);
        }
    }

    public void CollectCoins()
    {
        coinCount++;
    }

    public int GetScore()
    {
        return score;
    }

    // Showing UI Result Functions
    void ShowScore()
    {
        scoreText.text = $"{score}";
        if (score > highScore)
            highScore = score;
    }

    void ShowCoinsCount()
    {
        coinText.text = $"{coinCount}";
    }

    void ShowDistance()
    {
        distance = playerController.transform.position.z + 68.0f;
        distanceText.text = (distance / 1000f).ToString("0.00" + "km");
    }

    void ShowFinalResult()
    {
        highScoreText.text = $"{highScore}";
        finalScoreText.text = $"Your Score  =  {score}";
        finalDistanceText.text = $"Distance Covered  =  {(distance / 1000f).ToString("0.00" + "km")}";
        ShowTimeSurvived();
        totalCoinText.text = totalCoins.ToString();
    }

    void ShowTimeSurvived()
    {
        int min = score / 60;
        int sec = score % 60;
        totalTimeSurviveText.text = $"Total Time Survived  =  {min}min {sec}sec";
    }


    // GameOver UI
    public void GameOver()
    {
        Time.timeScale = 0f;
        totalCoins += coinCount;

        gamePlayPanel.SetActive(false);
        gameOverPanel.SetActive(true);

        PlayerPrefs.SetInt("highscore", highScore);
        PlayerPrefs.SetInt("totalcoins", totalCoins);
        ShowFinalResult();

        SoundManager.instance.PlayGameOverSFX();
        SoundManager.instance.StopBGM();
    }



    // Button Onclick Functions
    public void OnClickReplay()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        Time.timeScale = 1f;
        //SoundManager.instance.PlayBGM();
        SoundManager.instance.PlayClickSFX();
    }
    public void OnClickHome()
    {
        SoundManager.instance.PlayClickSFX();
        SceneManager.LoadScene(0);
        if (Time.timeScale == 0f)
            Time.timeScale = 1f;
    }

    public void OnClickInventory()
    {
        SoundManager.instance.PlayClickSFX();
        SceneManager.LoadScene(2);
        if (Time.timeScale == 0f)
            Time.timeScale = 1f;
    }
    public void OnClickExit()
    {
        Application.Quit();
#if UNITY_EDITOR 
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        SoundManager.instance.StopBGM();
    }
    public void OnClickQuit()
    {
        SoundManager.instance.PlayClickSFX();
        confirmQuit.SetActive(false);
        GameOver();
    }
    public void OnClickPause()
    {
        SoundManager.instance.PlayClickSFX();
        Time.timeScale = 0f;
        pause.gameObject.SetActive(false);
        play.gameObject.SetActive(true);
        confirmQuit.SetActive(true);
        SoundManager.instance.PauseBGM();
    }
    public void OnClickPlay()
    {
        SoundManager.instance.PlayClickSFX();
        Time.timeScale = 1f;
        play.gameObject.SetActive(false);
        pause.gameObject.SetActive(true);
        confirmQuit.SetActive(false);
        SoundManager.instance.ResumeBGM();
    }
}