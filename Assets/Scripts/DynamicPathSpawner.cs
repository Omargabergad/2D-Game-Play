using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class DynamicPathSpawner : MonoBehaviour
{
    [Header("Main References")]
    public GameObject enemyPrefab; // الـ Prefab بتاع العدو
    public Transform player;       // البطل (Player)
    public Transform finishLine;   // خط النهاية

    [Header("Spawn Limits (The Balance)")]
    [Tooltip("أقصى عدد أعداء مسموح بوجودهم في الشاشة حالياً")]
    public int maxEnemiesAtOnce = 3;
    [Tooltip("إجمالي عدد الأعداء اللي هيظهروا في المرحلة كلها")]
    public int totalLevelEnemies = 15;
    [Tooltip("الوقت بين ظهور كل عدو والتاني")]
    public float spawnInterval = 5f;

    [Header("Spawn Distance")]
    public float minDistanceAhead = 10f; // يظهر بعيد عن اللاعب بقد إيه
    public float maxDistanceAhead = 15f;
    public float groundY = -2f; // مستوى الأرض

    [Header("Anti-Stacking Settings")]
    public float checkRadius = 1.5f; // مساحة الفحص عشان ميظهروش فوق بعض
    public LayerMask enemyLayer;    // الـ Layer بتاع الأعداء

    private int spawnedSoFar = 0;
    private List<GameObject> activeEnemies = new List<GameObject>();

    private void Start()
    {
        // بنبدأ روتين ظهور الأعداء
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        // هيفضل شغال طول ما اللاعب مخلصش العدد الكلي للأعداء
        while (spawnedSoFar < totalLevelEnemies)
        {
            // 1. تنظيف القائمة من الأعداء اللي ماتوا (Destroyed)
            activeEnemies.RemoveAll(e => e == null);

            // 2. فحص لو العدد الحالي أقل من المسموح به في الشاشة
            if (activeEnemies.Count < maxEnemiesAtOnce)
            {
                // 3. فحص لو اللاعب لسه بعيد عن خط النهاية بمسافة كافية
                if (player != null && finishLine != null)
                {
                    if (player.position.x < finishLine.position.x - minDistanceAhead)
                    {
                        SpawnOneEnemy();
                        // ننتظر الوقت المحدد قبل ما نحاول ننزل واحد تاني
                        yield return new WaitForSeconds(spawnInterval);
                    }
                }
            }

            // انتظار بسيط جداً قبل الفحص التالي لو العدد كامل
            yield return new WaitForSeconds(0.5f);
        }

        Debug.Log("🏁 العتبة اكتملت! تم ظهور كل الأعداء المحددين للمرحلة.");
    }

    private void SpawnOneEnemy()
    {
        // اختيار نقطة عشوائية أمام اللاعب
        float randomX = player.position.x + Random.Range(minDistanceAhead, maxDistanceAhead);

        // التأكد إن النقطة مش بعد خط النهاية
        if (randomX > finishLine.position.x - 1f)
            randomX = finishLine.position.x - 2f;

        Vector2 spawnPos = new Vector2(randomX, groundY);

        // فحص لو المكان ده فيه عدو تاني واقف عشان ميظهروش فوق بعض
        Collider2D hit = Physics2D.OverlapCircle(spawnPos, checkRadius, enemyLayer);

        if (hit == null)
        {
            // إنشاء العدو
            GameObject newEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);

            // --- ربط البيانات فوراً ---

            // 1. تعريف العدو بمكان اللاعب عشان يبدأ يطارده
            EnemyAI ai = newEnemy.GetComponent<EnemyAI>();
            if (ai != null) ai.player = this.player;

            // 2. لف وجه العدو ناحية اللاعب فوراً (بناءً على مكانه)
            Vector3 enemyScale = newEnemy.transform.localScale;
            if (spawnPos.x > player.position.x)
            {
                // لو العدو على يمين اللاعب يلف شمال
                enemyScale.x = -Mathf.Abs(enemyScale.x);
            }
            else
            {
                // لو العدو على شمال اللاعب يفضل يمين
                enemyScale.x = Mathf.Abs(enemyScale.x);
            }
            newEnemy.transform.localScale = enemyScale;

            // 3. إضافة العدو للقائمة النشطة وزيادة العداد الكلي
            activeEnemies.Add(newEnemy);
            spawnedSoFar++;

            Debug.Log($"👾 Spawned: {spawnedSoFar}/{totalLevelEnemies} | Active on Screen: {activeEnemies.Count}");
        }
    }

    // رسم دائرة الفحص في المحرر للتأكد من المقاسات
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        if (player != null)
        {
            Vector3 center = new Vector3(player.position.x + minDistanceAhead, groundY, 0);
            Gizmos.DrawWireCube(center, new Vector3(maxDistanceAhead - minDistanceAhead, 1, 0));
        }
    }
}