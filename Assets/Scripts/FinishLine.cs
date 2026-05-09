using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class FinishLineTrigger : MonoBehaviour
{
    public string victorySceneName = "VictoryScene";

    // Notice: We completely deleted the local DifficultyLevel enum!

    [Header("UI Settings")]
    public TextMeshProUGUI warningText;
    public float messageDisplayTime = 3f;

    private void Start()
    {
        if (warningText != null)
        {
            warningText.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("⚠️ يا عمر، أنت مش ساحب نص التحذير في خانة Warning Text على أوبجكت خط النهاية!");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. فحص لو اللي خبط هو اللاعب
        if (collision.CompareTag("Player"))
        {
            Debug.Log("🏁 اللاعب لمس خط النهاية، جاري فحص السكور...");

            if (UIManager.instance != null)
            {
                int currentScore = UIManager.instance.currentScore;

                // This now gets the score based on the EnemySpawner's difficulty!
                int requiredScore = GetRequiredScore();

                if (currentScore >= requiredScore)
                {
                    Debug.Log("✅ السكور كفاية! مبروك الفوز.");
                    PlayerPrefs.SetInt("FinalScore", currentScore);
                    SceneManager.LoadScene(victorySceneName);
                }
                else
                {
                    int pointsNeeded = requiredScore - currentScore;
                    Debug.Log($"❌ السكور مش كفاية. محتاج {pointsNeeded} كمان.");

                    if (warningText != null)
                    {
                        StopAllCoroutines();
                        StartCoroutine(ShowWarningMessage(pointsNeeded));
                    }
                }
            }
            else
            {
                Debug.LogError("❗ الـ UIManager.instance مش موجود في المشهد! تأكد إن السكريبت موجود على GameManager.");
            }
        }
    }

    // --- THE MAGIC HAPPENS HERE ---
    private int GetRequiredScore()
    {
        int score = 40; // Default to easy just in case

        // 1. Find the EnemySpawner script that is attached to your GameManager
        EnemySpawner spawner = FindObjectOfType<EnemySpawner>();

        // 2. Read the difficulty setting directly from that spawner!
        if (spawner != null)
        {
            switch (spawner.difficulty)
            {
                case EnemySpawner.GameDifficulty.Easy: score = 40; break;
                case EnemySpawner.GameDifficulty.Medium: score = 60; break;
                case EnemySpawner.GameDifficulty.Hard: score = 100; break;
            }
        }
        else
        {
            Debug.LogError("⚠️ Could not find the EnemySpawner in the scene!");
        }

        return score;
    }

    private IEnumerator ShowWarningMessage(int pointsNeeded)
    {
        warningText.text = $"You need {pointsNeeded} more points to finish!";
        warningText.gameObject.SetActive(true);

        Debug.Log("📱 رسالة التحذير مفروض تكون ظهرت دلوقتي على الشاشة.");

        yield return new WaitForSeconds(messageDisplayTime);

        warningText.gameObject.SetActive(false);
    }
}