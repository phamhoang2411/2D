using UnityEngine;
using UnityEngine.UI;
using System.Collections;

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
    public GameObject prefabHeal;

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

    //hồi máu
    private bool isRegenerating = false;
    private Coroutine regenCoroutine;

    public bool canDoubleAttack = false; // Tick trong prefab boss
    private bool isDoubleAttackMode = false; // Tự động bật khi máu < 50%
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
        isDoubleAttackMode = canDoubleAttack && currentHealth <= maxHealth / 2;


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

            if (Time.time - lastAttackTime >= attackCooldown )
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
        if (canDoubleAttack && isDoubleAttackMode)
        {
            // Đánh 2 đòn, KHÔNG gọi attack thường nữa
            animator.SetBool("AttackDouble", true);
            animator.SetBool("Attack", false); // animation này có 2 event gọi DealDamageToPlayer()
        }
        else
        {
            // Đánh thường
            animator.SetBool("Attack", true);// kết thúc bằng Event gọi EndAttack()
        }
    }

    public void EndAttack() // Gọi từ animation event cuối Attack
    {
        animator.SetBool("Attack", false);

        // Chỉ gọi nếu đúng điều kiện double attack
        if (canDoubleAttack && currentHealth <= maxHealth / 2)
        {
            animator.SetBool("AttackDouble",false);
            // hoặc SetBool nếu bạn đang dùng Bool (và đã tạo sẵn parameter đó)
        }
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

        if (canDoubleAttack && !isDoubleAttackMode && currentHealth <= maxHealth / 2)
        {
            isDoubleAttackMode = true; // Bật chế độ double attack
        }

        if (currentHealth <= 0)
            Die();
    }

    void UpdateHealthBar()
    {
        if (healthSlider != null)
        {
            animator.SetTrigger("Hit");
            healthSlider.value = currentHealth;
        }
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
        Instantiate(prefabHeal, transform.position, Quaternion.identity);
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


    //Hồi máu
    public void StartRegenerateHealth()
    {
        if (currentHealth >= maxHealth || isDead) return;

        if (!isRegenerating)
        {
            regenCoroutine = StartCoroutine(RegenerateHealthCoroutine());
        }
    }

    private IEnumerator RegenerateHealthCoroutine()
    {
        isRegenerating = true;

        while (currentHealth < maxHealth && !isDead)
        {
            currentHealth += 2;
            UpdateHealthBar();
            yield return new WaitForSeconds(1f);
        }

        isRegenerating = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Trap"))
        {
            currentHealth -= currentHealth;
            UpdateHealthBar();
            animator.SetTrigger("Die");
            if (currentHealth <= 0)
            {
                Die();
            }
        }
    }
}
