using UnityEngine;
using UnityEngine.UI;
using System.Collections; // ضرورية عشان الـ IEnumerator يشتغل

public class Enemy : MonoBehaviour
{
    [Header("Player Stats")]
    public int maxHealth = 100;
    private int currentHealth;
    private bool isDead = false;

    [Header("Knockback Settings")]
    public float knockbackForce = 12f;
    private Rigidbody2D rb;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float checkRadius = 0.2f;
    public LayerMask groundLayer;
    public bool isGrounded;

    [Header("Visual Effects")]
    private SpriteRenderer spriteRenderer;
    public ParticleSystem damageParticles;
    public GameObject floatingTextPrefab;

    public int attackDamage = 10; // The base damage before any difficulty bonuses

    void Start()
    {
        // --- YOUR ORIGINAL CODE ---
        currentHealth = maxHealth;

        rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = GetComponentInParent<Rigidbody2D>();

        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (rb != null) rb.freezeRotation = true;

        if (damageParticles == null)
        {
            damageParticles = GetComponentInChildren<ParticleSystem>();
        }

        // --- NEW DYNAMIC DIFFICULTY CODE ---
        if (UIManager.instance != null)
        {
            // 1. Get the current score
            int score = UIManager.instance.currentScore;

            // 2. The Math: For every 30 points, add 5 extra damage to this enemy
            int bonusDamage = (score / 30) * 5;
            attackDamage += bonusDamage;

            // 3. Make them faster! 
            EnemyAI aiScript = GetComponent<EnemyAI>();
            if (aiScript != null)
            {
                // Increases speed by 10% for every 30 points
                float speedMultiplier = 1f + ((score / 30) * 0.1f);

                // IMPORTANT: Remove the "//" on the line below to activate the speed boost.
                // If your AI script uses a different name for speed (like 'moveSpeed'), change the word 'speed' to match it!
                // aiScript.speed = aiScript.speed * speedMultiplier; 
            }
        }
    }

    void Update()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);
        }
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection)
    {
        if (isDead) return;
        // 1. نجيب سكريبت الذكاء الاصطناعي عشان نسأله
        EnemyAI ai = GetComponent<EnemyAI>();

        // 2. التحقق من نجاح الصد
        if (ai != null && ai.TryToBlock())
        {
            Debug.Log("🛡️ Attack Blocked!");

            // ارتداد خفيف وقت الصد (عشان يحس بوزن الضربة بس ميرجعش لورا أوي)
            if (rb != null)
            {
                rb.linearVelocity = Vector2.zero;
                rb.AddForce(knockbackDirection * (knockbackForce * 0.4f), ForceMode2D.Impulse);
            }

            // لو عندك دالة بتظهر كلمة "Block" ممكن تستدعيها هنا
            // حالياً هنبعت 0 لدالة الأرقام كدليل إنه ماخدش دمج
            SpawnDamageText(0);

            // 🛑 بنوقف الدالة هنا عشان مياخدش دمج ولا ينزف ولا يعمل وميض أحمر
            return;
        }

        // ==========================================
        // 3. الكود بتاعك الأساسي (لو مقدرش يصد)
        // ==========================================

        currentHealth -= damage;
        Debug.Log("💥 Hit! Current Health: " + currentHealth);

        // تنفيذ الارتداد الكامل
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
        }

        // إظهار رقم الضرر
        SpawnDamageText(damage);

        // وميض أحمر
        if (spriteRenderer != null)
        {
            StopAllCoroutines();
            StartCoroutine(HitFeedback());
        }

        // تشغيل النزيف
        if (damageParticles != null)
        {
            damageParticles.Play();
        }

        // التحقق من الموت
        if (currentHealth <= 0)
        {
            PlayerTwoDies();
        }
    }

    void SpawnDamageText(int amount)
    {
        if (floatingTextPrefab != null)
        {
            GameObject ft = Instantiate(floatingTextPrefab, transform.position + new Vector3(0, 2f, -1f), Quaternion.identity);
            ft.GetComponent<FloatingText>().SetText(amount.ToString());
        }
    }

    IEnumerator HitFeedback()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.white;
        }
    }

    void PlayerTwoDies()
    {
        isDead = true;
        // 1. Give the player 10 points!
        if (UIManager.instance != null)
        {
            UIManager.instance.AddScore(10);
        }

        // 2. Turn off AI and Collider
        EnemyAI aiScript = GetComponent<EnemyAI>();
        if (aiScript != null) aiScript.enabled = false;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;

        // 3. Play animation and destroy
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null) anim.SetTrigger("die");

        Destroy(gameObject, 1.5f);
    }
    void Die()
    {
        PlayerTwoDies();
    }
}