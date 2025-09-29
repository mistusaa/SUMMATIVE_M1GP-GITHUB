using UnityEngine;
using TMPro; // TextMeshPro

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("UI References")]
    public TMP_Text levelText;
    public TMP_Text coinText;

    [Header("Level Info")]
    public string currentLevelName = "GameScene1";
    private int coins = 0;

    private void Awake()
    {
        // Make sure there’s only one GameManager
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        UpdateUI();
    }

    public void AddCoin(int amount)
    {
        coins += amount;
        UpdateUI();
    }

    public void SetLevel(string levelName)
    {
        currentLevelName = levelName;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (levelText != null)
            levelText.text = "Level: " + currentLevelName;

        if (coinText != null)
            coinText.text = "Coins: " + coins;
    }
}
