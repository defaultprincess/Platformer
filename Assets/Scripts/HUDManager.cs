using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }

    [Header("HUD Text References")]
    public TMP_Text scoreText;
    public TMP_Text coinText;
    public TMP_Text timeText;
    public TMP_Text worldText;
    public TMP_Text livesText;

    [Header("Overlay Messages")]
    public TMP_Text messageText;

    [Header("Settings")]
    public float startTime = 100f;
    public string worldLabel = "1-1";
    public int startLives = 3;

    int _score;
    int _coins;
    float _timeRemaining;
    bool _timerRunning;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        _score = 0;
        _coins = 0;
        _timeRemaining = startTime;
        _timerRunning = true;

        if (worldText != null) worldText.text = worldLabel;
        if (livesText != null) livesText.text = $"x {startLives:D2}";
        if (messageText != null) messageText.gameObject.SetActive(false);

        RefreshHUD();
    }

    void Update()
    {
        if (!_timerRunning) return;

        _timeRemaining -= Time.deltaTime;

        if (_timeRemaining <= 0f)
        {
            _timeRemaining = 0f;
            _timerRunning = false;
            OnTimeUp();
        }

        if (timeText != null)
            timeText.text = Mathf.CeilToInt(_timeRemaining).ToString("D3");
    }

    public void AddScore(int amount)
    {
        _score += amount;
        if (scoreText != null)
            scoreText.text = _score.ToString("D6");
    }

    public void AddCoin()
    {
        _coins++;
        AddScore(100);
        if (coinText != null)
            coinText.text = $"x {_coins:D2}";
    }

    public void StopTimer()
    {
        _timerRunning = false;
    }

    public void ShowMessage(string msg)
    {
        if (messageText == null) return;
        messageText.text = msg;
        messageText.gameObject.SetActive(true);
    }

    public void ShowWin()
    {
        StopTimer();
        ShowMessage("Level Clear!");
    }

    void RefreshHUD()
    {
        if (scoreText != null) scoreText.text = _score.ToString("D6");
        if (coinText != null) coinText.text = $"x {_coins:D2}";
        if (timeText != null) timeText.text = Mathf.CeilToInt(_timeRemaining).ToString("D3");
    }

    void OnTimeUp()
    {
        Debug.Log("Time's up! Player failed.");
        ShowMessage("Time's Up!");
    }
}