using UnityEngine;
using Unity.FPS.Game;
using Unity.FPS.Gameplay;

public class ScoreManager : MonoBehaviour
{
    public float parTimeInSeconds = 60f;
    public int pointsPerHealth = 100;
    public int pointsPerSecondSaved = 250;

    private float m_ElapsedTime;
    private bool m_IsGameActive = true;
    private Health m_PlayerHealth;

    void Start()
    {
        PlayerCharacterController player = FindFirstObjectByType<PlayerCharacterController>();
        if (player != null)
        {
            m_PlayerHealth = player.GetComponent<Health>();
        }

        EventManager.AddListener<GameOverEvent>(OnGameOver);
        EventManager.AddListener<AllObjectivesCompletedEvent>(OnAllObjectivesCompleted);
    }

    void Update()
    {
        if (m_IsGameActive)
        {
            m_ElapsedTime += Time.deltaTime;
        }
    }

    void OnAllObjectivesCompleted(AllObjectivesCompletedEvent evt)
    {
        SaveScores();
    }

    void OnGameOver(GameOverEvent evt)
    {
        if (evt.Win)
        {
            SaveScores();
        }
    }

    public void SaveScores()
    {
        if (!m_IsGameActive) return;
        m_IsGameActive = false;

        float remainingHealth = m_PlayerHealth != null ? m_PlayerHealth.CurrentHealth : 0f;
        int healthBonus = Mathf.RoundToInt(remainingHealth) * pointsPerHealth;

        float secondsSaved = Mathf.Max(0f, parTimeInSeconds - m_ElapsedTime);
        int timeBonus = Mathf.RoundToInt(secondsSaved) * pointsPerSecondSaved;

        int totalScore = healthBonus + timeBonus;

        int highestScore = PlayerPrefs.GetInt("HighestScore", 0);
        if (totalScore > highestScore)
        {
            highestScore = totalScore;
            PlayerPrefs.SetInt("HighestScore", highestScore);
        }

        PlayerPrefs.SetInt("LastTimeBonus", timeBonus);
        PlayerPrefs.SetInt("LastHealthBonus", healthBonus);
        PlayerPrefs.SetInt("LastScore", totalScore);
        PlayerPrefs.Save();

    }

    void OnDestroy()
    {
        EventManager.RemoveListener<GameOverEvent>(OnGameOver);
        EventManager.RemoveListener<AllObjectivesCompletedEvent>(OnAllObjectivesCompleted);
    }
}