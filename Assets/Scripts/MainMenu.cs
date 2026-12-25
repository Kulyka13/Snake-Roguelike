using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("Налаштування сцен")]
    public string gameSceneName = "Game";

    [Header("UI (TextMeshPro)")]
    public TMP_Text highScoreText;

    private const string HighScoreKey = "SnakeRoguelike_HighScore";

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        SubscribeToLocalization();
        UpdateHighScoreUI();
    }

    private void Start()
    {
        SubscribeToLocalization();
        UpdateHighScoreUI();
    }

    private void OnDisable()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= UpdateHighScoreUI;
    }

    private void SubscribeToLocalization()
    {
        if (LocalizationManager.Instance == null) return;
        LocalizationManager.Instance.OnLanguageChanged -= UpdateHighScoreUI;
        LocalizationManager.Instance.OnLanguageChanged += UpdateHighScoreUI;
    }

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void ResetHighScore()
    {
        PlayerPrefs.DeleteKey(HighScoreKey);
        PlayerPrefs.Save();
        UpdateHighScoreUI();
    }

    public void QuitGame()
    {
        Debug.Log("Вихід із гри...");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ToggleLanguage()
    {
        LocalizationManager.Instance?.ToggleLanguage();
    }

    private void UpdateHighScoreUI()
    {
        if (highScoreText != null)
        {
            int best = PlayerPrefs.GetInt(HighScoreKey, 0);
            string label = LocalizationManager.Instance != null
                ? LocalizationManager.Instance.Get("record_label")
                : "Рекорд";
            highScoreText.text = $"{label}: {best}";
        }
    }
}