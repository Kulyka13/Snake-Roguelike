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

    void Awake()
    {
        Time.timeScale = 1f;
        UpdateHighScoreUI();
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

    private void UpdateHighScoreUI()
    {
        if (highScoreText != null)
        {
            int best = PlayerPrefs.GetInt(HighScoreKey, 0);
            highScoreText.text = $"Рекорд: {best}";
        }
    }
}