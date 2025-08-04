using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float detectionRange = 15f;
    public float attackRange = 2;
    public int damage = 1;
    public float attackCooldown = 1.5f;
    public LayerMask playerLayer;
    public int maxHealth = 3;

    private int currentHealth;
    private Rigidbody2D rb;
    private Animator animator;
    private Transform player;
    private bool isFacingRight = true;
    private float lastAttackTime = -Mathf.Infinity;
    private bool isDead = false; // Thêm biến này để kiểm tra trạng thái chết
    public float knockbackForce = 5f; // Thêm biến này để điều chỉnh lực đẩy lùi

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null)
        {
          
            return;
        }
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        Debug.Log("Distance to player: " + distanceToPlayer);

        if (distanceToPlayer <= detectionRange && distanceToPlayer > attackRange)
        {
            MoveTowardsPlayer();
            animator.SetBool("isAttacking", false);
        }
        else if (distanceToPlayer <= attackRange)
        {
           
            animator.SetBool("isAttacking", true);
            TryAttack();
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("isAttacking", false);
        }

        FlipSprite();
    }

    void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
        animator.SetFloat("speed", Mathf.Abs(rb.linearVelocity.x));
    }

    void TryAttack()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            lastAttackTime = Time.time;
            animator.SetTrigger("Attack"); // Kích hoạt animation tấn công
            // Không gây damage trực tiếp ở đây, mà để Animation Event gọi hàm DealDamageToPlayer
        }
    }

    // Hàm này sẽ được gọi bởi Animation Event trong animation Attack
    public void DealDamageToPlayer()
    {
        Debug.Log("Enemy gây sát thương!");
        Collider2D hit = Physics2D.OverlapCircle(transform.position, attackRange, playerLayer);
        if (hit != null && hit.CompareTag("Player"))
        {
            Vector2 knockbackDir = (hit.transform.position - transform.position).normalized;
            hit.GetComponent<PlayerController>().TakeDamage(damage, knockbackDir);
        }
    }

    void FlipSprite()
    {
        if (player == null) return;
        if (player.position.x > transform.position.x && !isFacingRight)
        {
            Flip();
        }
        else if (player.position.x < transform.position.x && isFacingRight)
        {
            Flip();
        }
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
        animator.SetTrigger("Hit");
        // Knockback - PHẢI đặt ở đây, trước khi kiểm tra chết
        rb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Hàm cũ để tương thích với các chỗ gọi cũ (nếu có)
    public void TakeDamage(int damage)
    {
        TakeDamage(damage, Vector2.zero);
    }

    void Die()
    {
        // TODO: Thêm animation chết, hiệu ứng nổ, âm thanh chết
        animator.SetBool("isDead",true);

        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;

        Destroy(gameObject);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }

    // TODO: Thêm thời gian bất tử sau khi bị tấn công (invincibility), drop vật phẩm khi chết, v.v.
}
