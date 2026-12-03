using UnityEngine;

public class Factory : MonoBehaviour
{
    [Header("Coin Prefabs")]
    public GameObject goldCoin;
    public GameObject silverCoin;
    public GameObject bronzeCoin;

    [Header("Spawn Position")]
    public float minX = -7f;
    public float maxX = 7f;
    public float spawnY = 9f;
    public float spawnZ = 0f;

    [Header("Spawn Interval")]
    public float minInterval = 0.3f;
    public float maxInterval = 0.8f;

    [Header("Fall Speed")]
    public float minSpeed = 2f;
    public float maxSpeed = 5f;

    [Header("Spawn Probability")]
    [Range(0f, 100f)]
    public float goldChance = 10f;

    [Range(0f, 100f)]
    public float silverChance = 30f;

    private float timer = 0f;
    private float nextInterval;

    void Start()
    {
        nextInterval = Random.Range(
            minInterval, maxInterval
        );
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= nextInterval)
        {
            SpawnCoin();

            timer = 0f;

            nextInterval = Random.Range(
                minInterval, maxInterval
            );
        }
    }

    void SpawnCoin()
    {
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition = new Vector3(
            randomX, spawnY, spawnZ
        );

        float chance = Random.Range(0f, 100f);

        GameObject selectedCoin;

        if (chance < goldChance)
        {
            selectedCoin = goldCoin;
        }
        else if (chance < goldChance + silverChance)
        {
            selectedCoin = silverCoin;
        }
        else
        {
            selectedCoin = bronzeCoin;
        }

        if (selectedCoin == null) return;

        GameObject newCoin = Instantiate(
            selectedCoin,
            spawnPosition,
            selectedCoin.transform.rotation
        );

        Coin coin = newCoin.GetComponent<Coin>();

        if (coin != null)
        {
            coin.fallSpeed = Random.Range(
                minSpeed, maxSpeed
            );
        }
    }
}