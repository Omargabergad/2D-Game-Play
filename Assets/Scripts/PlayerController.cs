using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Effects")]
    [SerializeField] private CameraShake cameraShake;

    [Header("Movement Settings")]
    public float speed = 5f;
    public float jumpForce = 7f;

    [Header("Defense Settings (NEW)")]
    public bool isBlocking = false; // هل اللاعب في حالة صد؟

    [Header("Detection Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float checkRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Attack Settings")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRange = 0.5f;
    [SerializeField] private LayerMask enemyLayers;

    [Header("Roll Settings")]
    public float rollSpeed = 10f;
    public float rollDuration = 0.5f;
    private bool isRolling = false;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip hitSound;
    public AudioClip attackSound;
    public AudioClip blockSound; // صوت الصد لو حابب تضيفه

    public int attackDamage = 10;
    public int maxHealth = 100;
    private int currentHealth;

    private Rigidbody2D rb;
    private float moveInput;
    private Animator anim;
    private SpriteRenderer spriteRenderer;
    private bool isGrounded;
    private bool isDead = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHealth = maxHealth;

        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    void Update()
    {
        if (isDead) return;

        // فحص ملامسة الأرض
        if (groundCheck != null)
            isGrounded = Physics2D.OverlapCircle(groundCheck.position, checkRadius, groundLayer);

        // 1. نظام الصد (Defense) باستخدام حرف F
        if (Input.GetKey(KeyCode.F) && isGrounded && !isRolling)
        {
            isBlocking = true;
            moveInput = 0; // نمنع الحركة وهو صادد
        }
        else
        {
            isBlocking = false;
        }

        // تحديث الـ Animator
        if (anim != null)
        {
            anim.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
            anim.SetBool("isJumping", !isGrounded);
            anim.SetBool("isBlocking", isBlocking); // لازم تضيف Bool في Animator بنفس الاسم
        }

        // نظام الدحرجة (Roll)
        if (Input.GetKeyDown(KeyCode.G) && !isRolling && !isBlocking)
        {
            StartCoroutine(Roll());
        }
    }

    void FixedUpdate()
    {
        if (isDead || isBlocking)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);

        // تعديل الـ Flip ليحافظ على الـ Scale الأصلي في الانسبكتور
        if (moveInput > 0)
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        else if (moveInput < 0)
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    // --- نظام الـ TakeDamage المعدل للصد ---
    public void TakeDamage(int damage, Vector2 knockback)
    {
        if (currentHealth <= 0 || isDead) return;

        // لو اللاعب صادد (Blocking)
        if (isBlocking)
        {
            Debug.Log("🛡️ Player blocked the damage!");

            // ارتداد خفيف جداً وقت الصد
            rb.AddForce(knockback * 2f, ForceMode2D.Impulse);

            if (audioSource != null && blockSound != null)
                audioSource.PlayOneShot(blockSound);

            return; // اخرج من الدالة، مش هياخد دمج
        }

        // لو مش صادد، ياخد الدمج العادي
        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (audioSource != null && hitSound != null)
            audioSource.PlayOneShot(hitSound);

        if (UIManager.instance != null)
            UIManager.instance.UpdateHealth(currentHealth);

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(knockback * 7f, ForceMode2D.Impulse);
        }

        StartCoroutine(DamageFlicker());

        if (currentHealth <= 0) Die();
    }

    // باقي الدوال (Move, Jump, Attack, Roll, Die, إلخ) كما هي في كودك الأصلي...
    public void Move(InputAction.CallbackContext context)
    {
        if (!isBlocking) moveInput = context.ReadValue<Vector2>().x;
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started && isGrounded && !isBlocking)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
    }

    public void Attack(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Started && currentHealth > 0 && !isBlocking)
        {
            if (anim != null) anim.SetTrigger("attack");
            if (audioSource != null && attackSound != null) audioSource.PlayOneShot(attackSound);
            if (attackPoint == null) return;

            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
            foreach (Collider2D enemy in hitEnemies)
            {
                if (enemy.gameObject == gameObject) continue;
                Vector2 knockbackDir = (enemy.transform.position - transform.position).normalized;
                enemy.GetComponent<Enemy>()?.TakeDamage(attackDamage, knockbackDir);
            }
        }
    }

    IEnumerator Roll()
    {
        isRolling = true;
        anim.SetTrigger("roll");
        float direction = transform.localScale.x < 0 ? -1f : 1f;
        rb.linearVelocity = new Vector2(direction * rollSpeed, rb.linearVelocity.y);
        yield return new WaitForSeconds(rollDuration);
        rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        isRolling = false;
    }

    IEnumerator DamageFlicker()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.white;
        }
    }

    void Die()
    {
        isDead = true;
        if (anim != null) anim.SetTrigger("die");
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
        GetComponent<Collider2D>().enabled = false;
        gameObject.tag = "Untagged";
        Invoke("HidePlayer", 1.5f);
        Invoke("RestartGame", 3f);
    }

    void HidePlayer() => spriteRenderer.enabled = false;
    void RestartGame() => SceneManager.LoadScene("GameOver");

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}