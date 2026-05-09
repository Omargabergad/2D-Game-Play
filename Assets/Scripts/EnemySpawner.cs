using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public enum GameDifficulty { Easy, Medium, Hard }

    [Header("Level Settings")]
    public GameDifficulty difficulty = GameDifficulty.Easy;
    public float timeBetweenSpawns = 4f; // Wait 4 seconds between enemies

    [Header("References")]
    public GameObject enemyPrefab; // Drag your EnemyDummy PREFAB here
    public Transform[] spawnPoints; // Where they appear from

    private int enemiesToSpawn;
    private int enemiesSpawned = 0;

    void Start()
    {
        // --- NEW CODE: Read the difficulty from the Main Menu ---
        // It checks PlayerPrefs. If it finds nothing, it defaults to 0 (Easy).
        int savedDifficulty = PlayerPrefs.GetInt("SelectedDifficulty", 0);

        if (savedDifficulty == 0) difficulty = GameDifficulty.Easy;
        else if (savedDifficulty == 1) difficulty = GameDifficulty.Medium;
        else if (savedDifficulty == 2) difficulty = GameDifficulty.Hard;
        // --------------------------------------------------------

        // 1. Set the number of enemies based on difficulty
        switch (difficulty)
        {
            case GameDifficulty.Easy:
                enemiesToSpawn = 5;
                break;
            case GameDifficulty.Medium:
                enemiesToSpawn = 12;
                break;
            case GameDifficulty.Hard:
                enemiesToSpawn = 25;
                break;
        }

        Debug.Log("Starting Level! Total enemies: " + enemiesToSpawn);
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (enemiesSpawned < enemiesToSpawn)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(timeBetweenSpawns);
        }

        Debug.Log("All enemies have been spawned!");
    }

    void SpawnEnemy()
    {
        if (spawnPoints.Length == 0) return;

        // Pick a random spawn point from your list
        Transform randomPoint = spawnPoints[Random.Range(0, spawnPoints.Length)];

        // Create the enemy
        GameObject newEnemy = Instantiate(enemyPrefab, randomPoint.position, Quaternion.identity);

        // Find the AI script and tell it who the player is
        EnemyAI aiScript = newEnemy.GetComponent<EnemyAI>();
        if (aiScript != null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                aiScript.player = playerObj.transform;
            }

            // Sync the enemy's stats with the Spawner's difficulty
            if (difficulty == GameDifficulty.Easy) aiScript.currentDifficulty = EnemyAI.DifficultyLevel.Easy;
            if (difficulty == GameDifficulty.Medium) aiScript.currentDifficulty = EnemyAI.DifficultyLevel.Medium;
            if (difficulty == GameDifficulty.Hard) aiScript.currentDifficulty = EnemyAI.DifficultyLevel.Hard;

            aiScript.ApplyDifficultySettings();
        }

        enemiesSpawned++;
    }
}