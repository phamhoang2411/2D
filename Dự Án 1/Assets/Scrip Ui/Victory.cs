using UnityEngine;
using UnityEngine.SceneManagement;

public class Victory : MonoBehaviour
{
    public GameObject victoryPanel;  // Gán panel Victory vào đây trong Inspector
    public string homeSceneName = "Home"; // Tên scene Home
    public float delayTime = 5f; // thời gian chờ

    private bool isTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isTriggered && collision.CompareTag("Player"))
        {
            isTriggered = true;

            // Hiện panel Victory
            if (victoryPanel != null)
            {
                victoryPanel.SetActive(true);
            }

            // Gọi hàm LoadScene sau delayTime giây
            Invoke("ReturnHome", delayTime);
        }
    }

    void ReturnHome()
    {
        SceneManager.LoadScene(0);
    }
}
