using UnityEngine;

public class EnemyHitbox : MonoBehaviour
{
    private int damage;
    private Vector2 knockbackDir;
    private bool hasHit = false; // chỉ gây dame 1 lần duy nhất

    public void Init(int damage, Vector2 direction)
    {
        this.damage = damage;
        this.knockbackDir = direction;
        Destroy(gameObject, 0.1f); // hủy nếu không va chạm
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit) return; //  tránh gây dame nhiều lần
        if (other.CompareTag("Player"))
        {
            PlayerController pc = other.GetComponent<PlayerController>();
            if (pc != null)
            {       
                pc.TakeDamage(damage, knockbackDir);
                hasHit = true; // đã đánh trúng
                Destroy(gameObject); // hủy ngay sau khi trúng
            }
        }
    }
}
