using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class EnemySpawnEffect : MonoBehaviour
{
    [Header("Emerge Settings")]
    public float spawnDuration = 1.5f; // وقت الخروج من الأرض (يفضل يكون أبطأ شوية من النمو)
    public float undergroundOffset = 2f; // المسافة اللي هيبدأ يطلع منها من تحت الأرض
    public ParticleSystem spawnParticles; // تأثير التراب أو الدخان

    private EnemyAI aiScript;
    private Rigidbody2D rb;
    private Collider2D col;

    void Start()
    {
        // بنجيب المكونات اللي محتاجين نتحكم فيها
        aiScript = GetComponent<EnemyAI>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        // 1. تعطيل الذكاء الاصطناعي، الجاذبية، والتصادم مؤقتاً
        if (aiScript != null) aiScript.enabled = false;
        if (rb != null) rb.bodyType = RigidbodyType2D.Kinematic; // إلغاء الجاذبية عشان ميقعش
        if (col != null) col.enabled = false; // إلغاء التصادم عشان ميخبطش في اللاعب وهو بيطلع

        // 2. تشغيل التأثير البصري (لو موجود) عند مستوى الأرض
        if (spawnParticles != null)
        {
            Instantiate(spawnParticles, transform.position, Quaternion.identity);
        }

        // 3. تشغيل حركة الخروج من الأرض
        StartCoroutine(EmergeFromGround());
    }

    IEnumerator EmergeFromGround()
    {
        // بنحفظ مكانه اللي المفروض يقف عليه (سطح الأرض)
        Vector3 finalPosition = transform.position;

        // بنحسب نقطة البداية (تحت الأرض)
        Vector3 startPosition = finalPosition - new Vector3(0, undergroundOffset, 0);

        // بننزل العدو تحت الأرض فوراً أول ما يظهر
        transform.position = startPosition;

        float timer = 0f;

        while (timer < spawnDuration)
        {
            timer += Time.deltaTime;
            // بنرفعه لفوق بنعومة من تحت الأرض لحد السطح
            transform.position = Vector3.Lerp(startPosition, finalPosition, timer / spawnDuration);
            yield return null;
        }

        // نتأكد إنه وصل بالظبط لسطح الأرض
        transform.position = finalPosition;

        // 4. نرجع نشغل الذكاء الاصطناعي والفيزياء عشان يبدأ يلعب
        if (aiScript != null) aiScript.enabled = true;
        if (rb != null) rb.bodyType = RigidbodyType2D.Dynamic; // نرجع الجاذبية
        if (col != null) col.enabled = true; // نرجع التصادم
    }
}