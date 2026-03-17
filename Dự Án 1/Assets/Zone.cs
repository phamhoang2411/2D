using UnityEngine;

public class Zone : MonoBehaviour
{
    public GameObject gameOverPanel;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("Player rơi khỏi map!");
            //PlayerController.OnPlayerDied?.Invoke(); // Gọi sự kiện chết
            Destroy(collision.gameObject); // Xoá player
            gameOverPanel.SetActive(true);
        }
    }
}
