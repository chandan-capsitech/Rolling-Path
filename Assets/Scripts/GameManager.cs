using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI homePageScoreText;
    [SerializeField] private TextMeshProUGUI homePageCoinsText;
    //[SerializeField] private GameObject player;
    [SerializeField] private Material[] materials;

    private int score;
    private int coins;

    void Awake()
    {
        if (SoundManager.instance == null)
        {
            Instantiate(Resources.Load("SoundManager"));
        }
    }
    void Start()
    {
        if (SoundManager.instance != null)
        {
            SoundManager.instance.PlayBGM();
        }
        int materialIdx = PlayerPrefs.GetInt("material");
        print(materialIdx);

        Renderer playerRender = GameObject.Find("Player").GetComponent<Renderer>();
        playerRender.material = materials[materialIdx];

        ShowHomePageData();
    }

    void Update()
    {

    }

    // Home Page UI data Show
    public void ShowHomePageData()
    {
        if (SceneManager.GetActiveScene().name == "Menu")
        {
            score = PlayerPrefs.GetInt("highscore");
            coins = PlayerPrefs.GetInt("totalcoins");

            homePageCoinsText.text = coins.ToString();
            homePageScoreText.text = score.ToString();
        }
        SoundManager.instance.PlayBGM();
    }

    public void OnClickStart()
    {
        SceneManager.LoadScene(1);
        SoundManager.instance.PlayClickSFX();
    }
}
