using UnityEngine;
using UnityEngine.UI;

public class GameOverCanvas : MonoBehaviour
{
    [Header("UI Elements")]
    public Text gameOverText;
    public Button replayButton;
    public Button quitButton;
    
    [Header("Animation")]
    public float fadeInSpeed = 2f;
    public CanvasGroup canvasGroup;
    
    void Start()
    {
        // Ẩn canvas ban đầu
        gameObject.SetActive(false);
        
        // Thiết lập button events
        if (replayButton != null)
        {
            replayButton.onClick.AddListener(OnReplayClicked);
        }
        
        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitClicked);
        }
        
        // Thiết lập CanvasGroup
        if (canvasGroup == null)
        {
            canvasGroup = GetComponent<CanvasGroup>();
        }
        
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
    }
    
    public void ShowGameOver()
    {
        gameObject.SetActive(true);
        
        // Reset alpha về 0 để bắt đầu fade in
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
            StartCoroutine(FadeIn());
        }
        else
        {
            // Nếu không có CanvasGroup, hiển thị ngay lập tức
            Debug.Log("Game Over Canvas xuất hiện!");
        }
    }
    
    System.Collections.IEnumerator FadeIn()
    {
        float elapsedTime = 0f;
        
        // Fade in từ trong suốt đến hiển thị hoàn toàn
        while (elapsedTime < fadeInSpeed)
        {
            elapsedTime += Time.unscaledDeltaTime; // Sử dụng unscaledDeltaTime vì game đã dừng
            canvasGroup.alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeInSpeed);
            yield return null;
        }
        
        canvasGroup.alpha = 1f;
        Debug.Log("Game Over Canvas fade in hoàn thành!");
    }
    
    void OnReplayClicked()
    {
        // Gọi GameManager để replay
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ResumeGame();
        }
        
        // Reload scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
    
    void OnQuitClicked()
    {
        // Khôi phục thời gian game trước khi thoát
        Time.timeScale = 1f;
        
        // Thoát game
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
}
