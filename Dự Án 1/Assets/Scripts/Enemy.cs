using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Thiết lập cơ bản")]
    public float detectionRange = 7f;
    public float attackRange = 1.5f;
    public float moveSpeed = 2f;
    public float attackCooldown = 2f;

    [Header("Thời gian animation (giúp reset boolean)")]
    public float attackAnimDuration = 0.5f;
    public float hitAnimDuration = 0.4f;

    [Header("Máu")]
    public int maxHealth = 3;

    [Header("Tham chiếu")]
    public Transform slashSpawnPoint;         // Nếu dùng hitbox rời
    public GameObject slashPrefab;            // Nếu dùng prefab nhát chém

    private int currentHealth;
    private bool isDead = false;
    private float lastAttackTime = -Mathf.Infinity;
    private float attackTimer = 0f;
    private float hitTimer = 0f;

    private Rigidbody2D rb;
    private Animator animator;
    private Transform player;
    private bool isFacingRight = true;
    private EnemyStats stats;

    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        stats = GetComponent<EnemyStats>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (isDead || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            SetIdle();
            return;
        }

        // Reset animation Attack
        if (animator.GetBool("Attack"))
        {
            attackTimer -= Time.deltaTime;
            if (attackTimer <= 0f)
                animator.SetBool("Attack", false);
        }

        // Reset animation Hit
        if (animator.GetBool("Hit"))
        {
            hitTimer -= Time.deltaTime;
            if (hitTimer <= 0f)
                animator.SetBool("Hit", false);
        }

        float distance = Vector2.Distance(transform.position, player.position);

        if (distance <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            SetIdle();

            if (Time.time - lastAttackTime >= attackCooldown &&
                !animator.GetBool("Attack"))
            {
                Attack();
                lastAttackTime = Time.time;
            }
        }
        else if (distance <= detectionRange)
        {
            MoveTowardsPlayer();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            SetIdle();
        }
    }

    void MoveTowardsPlayer()
    {
        Vector2 dir = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(dir.x * moveSpeed, rb.linearVelocity.y);
        animator.SetFloat("Speed", Mathf.Abs(rb.linearVelocity.x));

        if ((dir.x > 0 && !isFacingRight) || (dir.x < 0 && isFacingRight))
            Flip();
    }

    void Attack()
    {
        animator.SetBool("Attack", true);
        attackTimer = attackAnimDuration;
    }

    public void DealDamageToPlayer() // ← Gọi từ Animation Event
    {
        if (isDead || player == null) return;

        float dist = Vector2.Distance(transform.position, player.position);
        if (dist <= attackRange)
        {
            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc != null)
            {
                int damage = stats != null ? stats.attackDamage : 1;
                Vector2 knockbackDir = (player.position - transform.position).normalized;
                pc.TakeDamage(damage, knockbackDir);
            }
        }

        // Nếu dùng prefab slash:
        /*
        if (slashPrefab != null && slashSpawnPoint != null)
        {
            GameObject slash = Instantiate(slashPrefab, slashSpawnPoint.position, Quaternion.identity);
            slash.GetComponent<EnemyHitbox>().Init(stats.attackDamage, dir);
        }
        */
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        animator.SetBool("Hit", true);
        hitTimer = hitAnimDuration;

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("Death2");
        Destroy(gameObject, 2f);
    }

    void SetIdle()
    {
        animator.SetFloat("Speed", 0f);
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}
