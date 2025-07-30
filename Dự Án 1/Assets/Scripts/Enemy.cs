using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
{
    [Header("Thiết lập cơ bản")]
    public float detectionRange = 7f;
    public float attackRange = 1.5f;
    public float moveSpeed = 2f;
    public float attackCooldown = 2f;

    [Header("Máu")]
    public int maxHealth = 3;
    public Slider healthSlider;

    [Header("Tham chiếu")]
    public Transform slashSpawnPoint;
    public GameObject slashPrefab;

    private int currentHealth;
    private bool isDead = false;
    private float lastAttackTime = -Mathf.Infinity;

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

        //THÊM: Gán giá trị ban đầu cho thanh máu
        if (healthSlider != null)
        {
            healthSlider.minValue = 0;
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Update()
    {

        if (isDead || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            SetIdle();
            return;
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
        animator.SetBool("Attack", true); // Set true, kết thúc bằng Animation Event gọi EndAttack()
    }

    public void EndAttack() // Gọi từ animation event cuối Attack
    {
        animator.SetBool("Attack", false);
    }

    public void DealDamageToPlayer() // Gọi từ animation event
    {
        if (isDead || player == null) return;

        if (slashPrefab != null && slashSpawnPoint != null)
        {
            Vector2 dir = (player.position - transform.position).normalized;
            GameObject slash = Instantiate(slashPrefab, slashSpawnPoint.position, Quaternion.identity);
            slash.GetComponent<EnemyHitbox>().Init(stats.attackDamage, dir);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;

        UpdateHealthBar();

        animator.SetBool("Hit", true); // Set true, kết thúc bằng animation event gọi EndHit()

        if (currentHealth <= 0)
            Die();
    }

    void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
    }

    public void EndHit() // Gọi từ animation event cuối Hit
    {
        animator.SetBool("Hit", false);
    }

    void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("Die");

        //THÊM: huỷ thanh máu nếu cần
        if (healthSlider != null)
        {
            Destroy(healthSlider.gameObject.transform.parent.gameObject); // xoá Canvas chứa Slider
        }

        Destroy(gameObject, 1f);

        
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
