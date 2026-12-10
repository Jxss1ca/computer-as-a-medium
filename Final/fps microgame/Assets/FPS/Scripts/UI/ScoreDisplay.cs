using UnityEngine;
using TMPro;

public class WinScreenScoreDisplay : MonoBehaviour
{
    public TextMeshProUGUI timeBonusText;
    public TextMeshProUGUI healthBonusText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highestScoreText;

    void Start()
    {
        int timeBonus = PlayerPrefs.GetInt("LastTimeBonus", 0);
        int healthBonus = PlayerPrefs.GetInt("LastHealthBonus", 0);
        int totalScore = PlayerPrefs.GetInt("LastScore", 0);
        int highestScore = PlayerPrefs.GetInt("HighestScore", 0);

        if (timeBonusText != null)
            timeBonusText.text = "Time Bonus: " + timeBonus.ToString("N0");

        if (healthBonusText != null)
            healthBonusText.text = "Health Bonus: " + healthBonus.ToString("N0");

        if (scoreText != null)
            scoreText.text = "Score: " + totalScore.ToString("N0");

        if (highestScoreText != null)
            highestScoreText.text = "Highest Score: " + highestScore.ToString("N0");
    }
}