using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;



public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenuUI;
    public Button btnResume;
    public Button btnNextLevel;
    public Button btnHome;

    private bool isPaused = false;
    void Start()
    {
        Time.timeScale = 1f;
        pauseMenuUI.SetActive(false);
        btnResume.onClick.AddListener(ResumeGame);
        btnHome.onClick.AddListener(GoHome);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }
    void PauseGame()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f; // Dừng game
        isPaused = true;
    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f; // Tiếp tục game
        isPaused = false;
    }



    public void GoHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0); // Đặt tên đúng theo scene home của bạn
    }

}
