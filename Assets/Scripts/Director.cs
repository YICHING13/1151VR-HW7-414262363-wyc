using UnityEngine;
using TMPro;

public class Director : MonoBehaviour
{
    public static Director Instance;

    [Header("Game Settings")]
    public float gameTime = 60f;

    [Header("UI")]
    public TMP_Text moneyText;
    public TMP_Text timerText;
    public GameObject gameOverPanel;
    public TMP_Text gameOverText;

    [Header("Game Objects")]
    public Factory factory;
    public PlayerController player;

    private int money = 0;
    private float remainingTime;
    private bool gameOver = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        money = 0;
        remainingTime = gameTime;

        gameOverPanel.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (gameOver) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            EndGame();
        }

        UpdateUI();
    }

    public void AddMoney(int value)
    {
        if (gameOver) return;

        money += value;

        UpdateUI();
    }

    void UpdateUI()
    {
        moneyText.text = "Money: " + money;

        timerText.text = "Timer: " +
            Mathf.CeilToInt(remainingTime);
    }

    void EndGame()
    {
        gameOver = true;

        factory.enabled = false;
        player.enabled = false;

        Coin[] coins = FindObjectsByType<Coin>(
            FindObjectsSortMode.None
        );

        foreach (Coin coin in coins)
        {
            Destroy(coin.gameObject);
        }

        gameOverPanel.SetActive(true);

        gameOverText.text =
            "GAME OVER\n\nTotal Money: " + money;
    }
}