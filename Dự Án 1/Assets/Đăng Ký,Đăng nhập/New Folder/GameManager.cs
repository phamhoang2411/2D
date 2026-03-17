using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("Game State")]
    public bool isGameOver = false;
    public bool isGamePaused = false;
    
    [Header("UI References")]
    public GameOverCanvas gameOverCanvas;
    
    void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        // Đăng ký event khi player chết
        PlayerController.OnPlayerDied += GameOver;
    }
    
    void OnDestroy()
    {
        // Hủy đăng ký event
        PlayerController.OnPlayerDied -= GameOver;
    }
    
    public void GameOver()
    {
        isGameOver = true;
        
        Debug.Log("=== GAME OVER BẮT ĐẦU ===");
        
        // Dừng toàn bộ game
        Time.timeScale = 0f;
        Debug.Log("✓ Game time đã dừng");
        
        // Dừng tất cả enemy
        StopAllEnemies();
        
        // Dừng tất cả particle effects
        StopAllParticleSystems();
        
        // Hiển thị Game Over Canvas
        if (gameOverCanvas != null)
        {
            gameOverCanvas.ShowGameOver();
            Debug.Log("✓ Game Over Canvas đã được kích hoạt");
        }
        else
        {
            Debug.LogError("❌ Game Over Canvas không được gán! Vui lòng gán trong Inspector.");
        }
        
        Debug.Log("=== GAME OVER HOÀN THÀNH ===");
    }
    
    void StopAllEnemies()
    {
        // Tìm tất cả enemy và dừng chúng
        Enemy[] allEnemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach (Enemy enemy in allEnemies)
        {
            if (enemy != null)
            {
                enemy.enabled = false; // Dừng script Enemy
                Rigidbody2D enemyRb = enemy.GetComponent<Rigidbody2D>();
                if (enemyRb != null)
                {
                    enemyRb.linearVelocity = Vector2.zero; // Dừng chuyển động
                }
            }
        }
        Debug.Log($"Đã dừng {allEnemies.Length} enemy!");
    }
    
    void StopAllParticleSystems()
    {
        // Dừng tất cả particle effects
        ParticleSystem[] allParticles = FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None);
        foreach (ParticleSystem ps in allParticles)
        {
            if (ps != null && ps.isPlaying)
            {
                ps.Stop();
            }
        }
        Debug.Log($"Đã dừng {allParticles.Length} particle system!");
    }
    
    public void ResumeGame()
    {
        isGameOver = false;
        Time.timeScale = 1f;
        Debug.Log("Game đã được khôi phục!");
    }
}
