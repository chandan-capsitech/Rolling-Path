using UnityEngine;
using UnityEngine.SceneManagement;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private GameObject[] ballsPrefabs;
    int curIdx = 0;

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

        curIdx = PlayerPrefs.GetInt("material");
        ShowBalls();
    }

    void Update()
    {

    }

    public void NextBall()
    {
        curIdx++;
        if (curIdx >= ballsPrefabs.Length)
            curIdx = 0;
        ShowBalls();
        SoundManager.instance.PlayClickSFX();
    }
    public void PrevBall()
    {
        curIdx--;
        if (curIdx < 0)
            curIdx = ballsPrefabs.Length - 1;
        ShowBalls();
        SoundManager.instance.PlayClickSFX();
    }

    public void OnClickPlay()
    {
        PlayerPrefs.SetInt("material", curIdx);
        SceneManager.LoadScene(1);
        SoundManager.instance.PlayClickSFX();
    }
    void ShowBalls()
    {
        for (int i = 0; i < ballsPrefabs.Length; i++)
        {
            ballsPrefabs[i].SetActive(i == curIdx);
        }
    }
}