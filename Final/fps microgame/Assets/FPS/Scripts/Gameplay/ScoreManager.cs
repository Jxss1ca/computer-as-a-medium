using UnityEngine;
using Unity.FPS.Game;

public class ScoreManager : MonoBehaviour
{
    [Header("Health Bonus Settings")]
    [Tooltip("Points awarded per remaining HP")]
    public int PointsPerHealth = 100;

    [Header("Time Bonus Settings")]
    [Tooltip("Target time in seconds to earn a time bonus")]
    public float TargetTimeSeconds = 120f;
    [Tooltip("Points awarded for each second remaining under TargetTimeSeconds")]
    public int PointsPerSecondRemaining = 250;

    private float elapsedTime = 0f;
    private Health playerHealth;
    private bool hasWon = false;

    void Start()
    {
        elapsedTime = 0f;
        hasWon = false;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerHealth = player.GetComponent<Health>();
        }

        Debug.Log($"[ScoreManager] Started! Player found: {player != null}, Health found: {playerHealth != null}");

        EventManager.AddListener<GameOverEvent>(OnGameOver);
        EventManager.AddListener<AllObjectivesCompletedEvent>(OnAllObjectivesCompleted);
    }

    void Update()
    {
        if (!hasWon)
        {
            elapsedTime += Time.deltaTime;
        }
    }

    void OnDestroy()
    {
        EventManager.RemoveListener<GameOverEvent>(OnGameOver);
        EventManager.RemoveListener<AllObjectivesCompletedEvent>(OnAllObjectivesCompleted);

        // Fallback: if the player is still alive when MainScene unloads to WinScene, save the score!
        if (!hasWon && playerHealth != null && playerHealth.CurrentHealth > 0f)
        {
            CalculateAndSaveFinalScore();
        }
    }

    void OnAllObjectivesCompleted(AllObjectivesCompletedEvent evt)
    {
        hasWon = true;
        CalculateAndSaveFinalScore();
    }

    void OnGameOver(GameOverEvent evt)
    {
        if (evt.Win)
        {
            hasWon = true;
            CalculateAndSaveFinalScore();
        }
    }

    void CalculateAndSaveFinalScore()
    {
        int healthBonus = 0;
        if (playerHealth != null)
        {
            healthBonus = Mathf.RoundToInt(playerHealth.CurrentHealth) * PointsPerHealth;
        }

        float secondsRemaining = Mathf.Max(0f, TargetTimeSeconds - elapsedTime);
        int timeBonus = Mathf.RoundToInt(secondsRemaining) * PointsPerSecondRemaining;
        int totalScore = healthBonus + timeBonus;
        Debug.Log($"[ScoreManager] SAVED -> TimeBonus: {timeBonus}, HealthBonus: {healthBonus}, Total: {totalScore}");

        PlayerPrefs.SetInt("HealthBonus", healthBonus);
        PlayerPrefs.SetInt("TimeBonus", timeBonus);
        PlayerPrefs.SetInt("LastScore", totalScore);

        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (totalScore > highScore)
        {
            PlayerPrefs.SetInt("HighScore", totalScore);
            PlayerPrefs.SetInt("IsNewHighScore", 1);
        }
        else
        {
            PlayerPrefs.SetInt("IsNewHighScore", 0);
        }

        PlayerPrefs.Save();
    }
}
