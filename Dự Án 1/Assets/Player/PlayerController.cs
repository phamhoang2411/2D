using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpForce = 9f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private bool isGrounded;
    private float moveInput;
    private Animator animator;
    private bool isFacingRight = true;

    public int maxHealth = 5;
    private int currentHealth;

    public HealthBar healthBar; // Thêm biến này để tham chiếu đến HealthBar

    public int pickupHealAmount = 100; // Lượng máu hồi khi nhặt vật phẩm tag "item"

    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayers;
    public int attackDamage = 1;
    public float attackRate = 2f; // số lần tấn công mỗi giây
    private float nextAttackTime = 0f;
    public int attack2Damage = 2; // Sát thương cho đòn tấn công kiểu 2

    private bool isDead = false; // Thêm biến này

    // Thêm biến tham chiếu collider ở đầu class
    private BoxCollider2D boxCollider;

    public float knockbackForce = 5f; // Lực đẩy lùi khi bị tấn công

    private bool isKnockback = false;
    private float knockbackTimer = 0f;
    private float knockbackDuration = 0.2f;

    //public static event System.Action OnPlayerDied;

    public float runSpeed = 8f; // tốc độ khi chạy
    private bool isRunning = false;
    public delegate void PlayerDiedHandler();
    public static event Action OnPlayerDied;
    void Awake()
    {
        currentHealth = maxHealth;
        if (healthBar != null)
        {
            healthBar.maxHealth = maxHealth;
            healthBar.currentHealth = currentHealth;
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    void Update()
    {
        // Nếu đang knockback thì không xử lý input
        if (isKnockback)
        {
            knockbackTimer -= Time.deltaTime;
            if (knockbackTimer <= 0f)
            {
                isKnockback = false;
            }
            return;
        }
        // Lấy input di chuyển ngang
        moveInput = Input.GetAxisRaw("Horizontal");

        // Kiểm tra phím Shift để chạy
        isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

        // Kiểm tra có đang đứng trên mặt đất không
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // Nhảy
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        // Lật hướng nhân vật khi di chuyển trái/phải
        if ((moveInput > 0 && !isFacingRight) || (moveInput < 0 && isFacingRight))
        {
            Flip();
        }

        // Set tham số animator
        if (animator != null)
        {
            animator.SetFloat("speed", Mathf.Abs(moveInput));
            animator.SetBool("isJumping", !isGrounded);
            animator.SetBool("isRunning", isRunning && moveInput != 0); // Thêm dòng này
        }

        if (Time.time >= nextAttackTime)
        {
            if (Input.GetKeyDown(KeyCode.K))
            {
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
            else if (Input.GetKeyDown(KeyCode.J))
            {
                Attack2();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }
    }

    void FixedUpdate()
    {
        // Nếu đang knockback thì không điều khiển di chuyển
        if (isKnockback) return;

        // Di chuyển trái/phải
        float speed = isRunning ? runSpeed : moveSpeed;
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection)
    {
        if (isDead) return;
        currentHealth -= damage;

        // Gọi animation hit
        if (animator != null)
            animator.SetTrigger("Hit");

        // Knockback
        rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
        isKnockback = true;
        knockbackTimer = knockbackDuration;

        // TODO: Thêm hiệu ứng bị trúng đòn, animation, âm thanh, bất tử tạm thời, v.v.

        if (healthBar != null)
        {
            healthBar.currentHealth = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }


    public void TakeDamage(int damage)
    {
        TakeDamage(damage, Vector2.zero);
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);
        if (healthBar != null)
        {
            healthBar.currentHealth = currentHealth;
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        // Kích hoạt animation chết
        if (animator != null)
            animator.SetTrigger("Die");

        // Vô hiệu hóa điều khiển
        this.enabled = false;




        // Dừng mọi chuyển động
        rb.linearVelocity = Vector2.zero;

        // Broadcast sự kiện dừng enemy
        OnPlayerDied?.Invoke();

        
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void Attack()
    {
        // Kích hoạt animation tấn công
        animator.SetTrigger("Attack");

        // Phát hiện enemy trong vùng tấn công
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            // Gây sát thương cho enemy
            enemy.GetComponent<Enemy>().TakeDamage(attackDamage);
        }
    }

    void Attack2()
    {
        // Kích hoạt animation tấn công kiểu 2
        animator.SetTrigger("Attack2");

        // Phát hiện enemy trong vùng tấn công
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

        foreach (Collider2D enemy in hitEnemies)
        {
            // Gây sát thương cho enemy với đòn tấn công 2
            enemy.GetComponent<Enemy>().TakeDamage(attack2Damage);
        }
    }

    // Vẽ vùng tấn công trong Scene view
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Hồi máu khi chạm vật phẩm có tag "item"
        if (other.CompareTag("Item"))
        {
            Heal(pickupHealAmount);
            Destroy(other.gameObject);
        }
    }

}