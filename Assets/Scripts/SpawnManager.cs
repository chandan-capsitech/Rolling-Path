using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class SpawnManager : MonoBehaviour
{

    private PlayerController playerController;

    [Header("Spawn Points")]
    [SerializeField] private Transform[] lanes;

    [Header("Prefabs")]
    [SerializeField] private GameObject[] rocksPrefabs;
    [SerializeField] private GameObject[] coinPrefabs;

    private float dynamicTimer;

    private float minSpawnTime = 30f;
    private float maxSpawnTime = 50f;
    void Start()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        StartCoroutine(RockTraffic());
        StartCoroutine(CoinSpawnning());
    }

    private IEnumerator RockTraffic()
    {
        yield return new WaitForSeconds(4.0f);
        while (true)
        {
            dynamicTimer = Random.Range(minSpawnTime, maxSpawnTime) / playerController.PlayerSpeed();
            SpawnRock();
            yield return new WaitForSeconds(dynamicTimer);
        }
    }

    private IEnumerator CoinSpawnning()
    {
        yield return new WaitForSeconds(10f);
        while (true)
        {
            SpawnCoins();
            yield return new WaitForSeconds(5.0f);
        }
    }


    void SpawnCoins()
    {
        int randomIdx = Random.Range(0, lanes.Length);
        int randomCoinPrefab = Random.Range(0, coinPrefabs.Length);

        Instantiate(coinPrefabs[randomCoinPrefab], lanes[randomIdx].position, Quaternion.identity);
    }

    void SpawnRock()
    {
        int randomIdx = Random.Range(0, lanes.Length);
        int randomVehicle = Random.Range(0, rocksPrefabs.Length);

        Instantiate(rocksPrefabs[randomVehicle], lanes[randomIdx].position, Quaternion.identity);
    }
}
