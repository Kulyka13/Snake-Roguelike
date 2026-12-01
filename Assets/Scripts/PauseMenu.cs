using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("Панелі та посилання")]
    public GameObject pausePanel;
    public GameObject modifierSelectionPanel; // панель вибору карток, щоб не накладалися
    public SnakeMovement snake;
    public ScoreManager scoreManager;

    [Header("Налаштування сцен")]
    public string mainMenuSceneName = "MainMenu";

    private bool _isPaused = false;

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        bool pausePressed = Keyboard.current.escapeKey.wasPressedThisFrame ||
                            Keyboard.current.pKey.wasPressedThisFrame;

        if (!pausePressed) return;

        if (_isPaused)
        {
            Resume();
        }
        else if (CanPause())
        {
            Pause();
        }
    }

    private bool CanPause()
    {
        if (snake != null && snake.IsDead) return false;
        if (modifierSelectionPanel != null && modifierSelectionPanel.activeInHierarchy) return false;
        if (Time.timeScale == 0f) return false;

        return true;
    }

    public void Pause()
    {
        _isPaused = true;
        Time.timeScale = 0f;

        if (scoreManager != null) scoreManager.SetHudVisible(false);
        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void Resume()
    {
        AudioManager.Instance?.PlayClick();
        _isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (scoreManager != null) scoreManager.SetHudVisible(true);
    }

    public void Restart()
    {
        AudioManager.Instance?.PlayClick();
        _isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);

        if (snake != null)
        {
            snake.RestartGame(); // всередині вже повертає Time.timeScale = 1f та вмикає HUD
        }
        else
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void LoadMainMenu()
    {
        AudioManager.Instance?.PlayClick();
        _isPaused = false;
        Time.timeScale = 1f; // обов'язково скидаємо, інакше головне меню завантажиться на паузі
        SceneManager.LoadScene(mainMenuSceneName);
    }
}