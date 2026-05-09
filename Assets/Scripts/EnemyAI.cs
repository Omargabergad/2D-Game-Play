using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
// [RequireComponent(typeof(Enemy))] // شلته مؤقتاً في الكومنت عشان ميعملش إيرور لو مش موجود
public class EnemyAI : MonoBehaviour
{
    public enum DifficultyLevel { Easy, Medium, Hard }

    [Header("Game Difficulty")]
    public DifficultyLevel currentDifficulty = DifficultyLevel.Medium;
    private bool canDefend; // هل العدو يقدر يدافع؟

    [Header("Targeting & Movement")]
    public Transform player;
    public float chaseRange = 10f;
    public float attackRange = 2.5f; // كبرنا المسافة عشان يقف بدري شوية ويضرب
    public float retreatRange = 1.5f; // المسافة اللي هيرجعها لورا لو هو في مستوى Hard

    [Header("Combat Hitbox (NEW)")]
    public Transform attackPoint; // نقطة بتمثل سلاح العدو
    public float attackRadius = 0.8f; // حجم ضربة السلاح
    public LayerMask playerLayer; // عشان نحدد إيه هو اللاعب
    public float damageDelay = 0.3f; // تأخير الدمج عشان يتوافق مع حركة الأنيميشن

    [Header("Base AI Stats")]
    public float baseSpeed = 3f;
    public int baseDamage = 10;
    public float baseAttackCooldown = 2f;

    private float currentSpeed;
    private int currentDamage;
    private float currentCooldown;
    private float nextAttackTime;
    private bool isAttacking = false; // عشان العدو ميتحركش وهو بيضرب

    private Rigidbody2D rb;
    private Animator anim;

    [Header("Blocking System")]
    private float lastBlockTime;
    private bool isBlockingAnimationRunning;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();

        ApplyDifficultySettings();
    }

    public void ApplyDifficultySettings()
    {
        switch (currentDifficulty)
        {
            case DifficultyLevel.Easy:
                currentSpeed = baseSpeed * 0.6f;
                currentDamage = Mathf.RoundToInt(baseDamage * 0.7f);
                currentCooldown = baseAttackCooldown * 1.5f;
                canDefend = false;
                break;
            case DifficultyLevel.Medium:
                currentSpeed = baseSpeed;
                currentDamage = baseDamage;
                currentCooldown = baseAttackCooldown;
                // المستوى المتوسط مش هيدافع ضد الـ patterns المفتوحة
                canDefend = false;
                break;
            case DifficultyLevel.Hard:
                currentSpeed = baseSpeed * 1.4f;
                currentDamage = Mathf.RoundToInt(baseDamage * 1.5f);
                currentCooldown = baseAttackCooldown * 0.6f;
                // المستوى الصعب هيبدأ يدافع ويتراجع تكتيكياً
                canDefend = true;
                break;
        }

        // Infinite Scaling Based on Score
        if (UIManager.instance != null)
        {
            int score = UIManager.instance.currentScore;
            currentDamage += (score / 30) * 5;
            currentSpeed *= 1f + ((score / 30) * 0.1f);
        }
    }

    public bool TryToBlock()
    {
        // لو العدو بيهاجم حالياً، مش هيعرف يصد
        if (isAttacking || isBlockingAnimationRunning) return false;

        if (currentDifficulty == DifficultyLevel.Easy)
        {
            return false; // السهل مبيصدش خالص
        }

        if (currentDifficulty == DifficultyLevel.Medium)
        {
            // المتوسط مبيعرفش يصد الهجمات المتتالية (الـ open-ended patterns)
            // لو اللاعب بيضرب ورا بعض بسرعة (أقل من ثانيتين)، العدو المتوسط هيفشل في الصد
            if (Time.time - lastBlockTime < 2f)
            {
                return false;
            }

            // لو الضربة فردية، عنده فرصة 40% إنه يصدها
            if (Random.value > 0.4f) return false;
        }

        if (currentDifficulty == DifficultyLevel.Hard)
        {
            // الصعب بيقدر يصد الـ patterns المفتوحة والمتتالية عادي
            // وعنده فرصة 75% إنه يصد أي ضربة
            if (Random.value > 0.75f) return false;
        }

        // لو الشروط اتحققت، العدو هيعمل بلوك
        StartCoroutine(PerformBlock());
        return true;
    }

    private IEnumerator PerformBlock()
    {
        isBlockingAnimationRunning = true;
        lastBlockTime = Time.time;

        if (anim != null) anim.SetTrigger("block");

        // وقف حركة العدو وهو بيصد
        StopMoving();

        // استنى لحد ما أنيميشن الصد يخلص (تقدر تعدل الـ 0.5f حسب طول الأنيميشن عندك)
        yield return new WaitForSeconds(0.5f);

        isBlockingAnimationRunning = false;
    }

    void Update()
    {
        if (player == null || isAttacking) return;

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            // لو العدو Hard واللاعب قريب جداً، ممكن يتراجع شوية (تكتيك دفاعي)
            if (canDefend && distance < retreatRange)
            {
                Retreat();
            }
            else
            {
                AttackPlayer();
            }
        }
        else if (distance <= chaseRange)
        {
            ChasePlayer();
        }
        else
        {
            StopMoving();
        }
    }

    void ChasePlayer()
    {
        if (Time.time < nextAttackTime) return;

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * currentSpeed, rb.linearVelocity.y);

        FlipTowardsPlayer(direction.x);

        if (anim != null) anim.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
    }

    void Retreat()
    {
        // خطوة لورا دفاعية للمستوى الـ Hard
        Vector2 direction = (transform.position - player.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * currentSpeed * 0.8f, rb.linearVelocity.y);

        // بيفضل باصص للاعب وهو بيرجع لورا
        FlipTowardsPlayer((player.position - transform.position).x);

        if (anim != null) anim.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
    }

    void StopMoving()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        if (anim != null) anim.SetFloat("speed", 0);
    }

    void AttackPlayer()
    {
        StopMoving();

        if (Time.time >= nextAttackTime)
        {
            StartCoroutine(PerformAttack());
        }
    }

    // كوروتين عشان نظبط وقت الدمج مع الأنيميشن
    IEnumerator PerformAttack()
    {
        isAttacking = true;
        nextAttackTime = Time.time + currentCooldown;

        if (anim != null) anim.SetTrigger("attack");

        // بنستنى جزء من الثانية لحد ما السيف يوصل للاعب في الأنيميشن
        yield return new WaitForSeconds(damageDelay);

        // بنعمل دائرة وهمية (Hitbox) عند السلاح ونشوف مين جواها
        if (attackPoint != null)
        {
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, playerLayer);

            // رسالة فحص 1: هل السيف لمس أي حاجة؟
            Debug.Log($"🗡️ العدو ضرب! الدائرة لمست عدد: {hitEnemies.Length} أجسام.");

            foreach (Collider2D hit in hitEnemies)
            {
                // رسالة فحص 2: إيه هو الجسم اللي السيف لمسه؟
                Debug.Log($"🔍 السيف لمس جسم اسمه: {hit.gameObject.name}");

                PlayerController p1 = hit.GetComponent<PlayerController>();
                if (p1 != null)
                {
                    Debug.Log("✅ العدو لقى البطل بنجاح وهيضربه دلوقتي!");
                    Vector2 knockbackDir = (player.position - transform.position).normalized;
                    knockbackDir += new Vector2(0, 0.5f);
                    p1.TakeDamage(currentDamage, knockbackDir);
                }
                else
                {
                    Debug.LogWarning("❌ العدو لمس جسم، بس الجسم ده معليهوش سكريبت PlayerController!");
                }
            }
        }
        else
        {
            Debug.LogError("⚠️ أنت نسيت تسحب الـ AttackPoint في الانسبكتور بتاع العدو!");
        }

        // بنستنى الأنيميشن يخلص قبل ما العدو يقدر يتحرك تاني
        yield return new WaitForSeconds(0.4f);
        isAttacking = false;
    }

    void FlipTowardsPlayer(float directionX)
    {
        if (directionX > 0) transform.localScale = new Vector3(1, 1, 1);
        else if (directionX < 0) transform.localScale = new Vector3(-1, 1, 1);
    }

    // الدالة دي بترسملك دائرة حمرا في يونتي عشان تظبط حجم ومكان ضربة العدو بعينك
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}