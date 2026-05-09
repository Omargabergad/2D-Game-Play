
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI healthText;

    public int currentScore = 0;

    void Awake()
    {
        if (instance == null) instance = this;
    }

    public void AddScore(int points)
    {
        currentScore += points;
        // The "if" statement stops the null error from happening!
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }
    }

    public void UpdateHealth(int health)
    {
        if (healthText != null)
        {
            healthText.text = "Health: " + health;
        }
    }
}