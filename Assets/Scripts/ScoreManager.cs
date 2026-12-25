using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [Header("Налаштування очок")]
    public int regularApplePoints = 10;
    public int miniApplePoints = 5;
    public int mutagenPoints = 25;
    public int portalPoints = 15;

    [Header("UI (TextMeshPro)")]
    public TMP_Text scoreText;
    public TMP_Text highScoreText;
    public GameObject gameOverPanel;
    public TMP_Text gameOverSummaryText;

    public int CurrentScore { get; private set; }
    public int HighScore { get; private set; }
    public GameObject effectsHudContainer;
    public GameObject pauseButton;
    public PlayfieldFrame playfieldFrame;

    private const string HighScoreKey = "SnakeRoguelike_HighScore";
    private bool _isNewRecordInRun = false;

    private void Awake()
    {
        ResolveReferences();
        SetHudVisible(true);
        HighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
    }

    private void ResolveReferences()
    {
        if (playfieldFrame == null)
        {
            playfieldFrame = FindFirstObjectByType<PlayfieldFrame>();
        }

        if (pauseButton == null || effectsHudContainer == null)
        {
            Transform searchRoot = null;
            if (scoreText != null)
                searchRoot = scoreText.transform.root;
            else
            {
                Canvas canvas = FindFirstObjectByType<Canvas>();
                if (canvas != null) searchRoot = canvas.transform;
            }

            if (searchRoot != null)
            {
                Transform[] children = searchRoot.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < children.Length; i++)
                {
                    if (pauseButton == null && children[i].name == "PauseButton")
                        pauseButton = children[i].gameObject;
                    else if (effectsHudContainer == null && children[i].name == "EffectHUD")
                        effectsHudContainer = children[i].gameObject;
                }
            }
        }
    }

    private void OnEnable()
    {
        SubscribeToLocalization();
        RefreshLocalizedUI();
    }

    private void Start()
    {
        SubscribeToLocalization();
        RefreshLocalizedUI();
    }

    private void OnDisable()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= RefreshLocalizedUI;
    }

    private void SubscribeToLocalization()
    {
        if (LocalizationManager.Instance == null) return;
        LocalizationManager.Instance.OnLanguageChanged -= RefreshLocalizedUI;
        LocalizationManager.Instance.OnLanguageChanged += RefreshLocalizedUI;
    }

    public void AddScore(int basePoints, SnakeEffectsManager effects = null)
    {
        if (basePoints <= 0) return;

        int multiplier = 1;
        if (effects != null)
        {
            if (effects.HasInversion) multiplier *= effects.inversionRewardMultiplier;
            if (effects.hasCoolStyle) multiplier *= 2;
        }

        CurrentScore += basePoints * multiplier;

        if (CurrentScore > HighScore)
        {
            HighScore = CurrentScore;
            _isNewRecordInRun = true;
            PlayerPrefs.SetInt(HighScoreKey, HighScore);
            PlayerPrefs.Save();
        }

        UpdateUI();
    }

    public void ShowGameOver()
    {
        SetHudVisible(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        UpdateGameOverSummary();
    }

    public void ResetRun()
    {
        CurrentScore = 0;
        _isNewRecordInRun = false;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        SetHudVisible(true);
        UpdateUI();
    }

    public void SetHudVisible(bool visible)
    {
        if (scoreText != null) scoreText.gameObject.SetActive(visible);
        if (highScoreText != null) highScoreText.gameObject.SetActive(visible);
        if (effectsHudContainer != null) effectsHudContainer.SetActive(visible);
        if (pauseButton != null) pauseButton.SetActive(visible);
        if (playfieldFrame != null) playfieldFrame.SetPanelsVisible(visible);
    }

    private void RefreshLocalizedUI()
    {
        UpdateUI();
        if (gameOverPanel != null && gameOverPanel.activeInHierarchy)
            UpdateGameOverSummary();
    }

    private void UpdateUI()
    {
        string scoreLabel = LocalizationManager.Instance != null
            ? LocalizationManager.Instance.Get("score_label")
            : "Рахунок";
        string recordLabel = LocalizationManager.Instance != null
            ? LocalizationManager.Instance.Get("record_label")
            : "Рекорд";

        if (scoreText != null) scoreText.text = $"{scoreLabel}: {CurrentScore}";
        if (highScoreText != null) highScoreText.text = $"{recordLabel}: {HighScore}";
    }

    private void UpdateGameOverSummary()
    {
        if (gameOverSummaryText == null) return;

        string scoreLabel = LocalizationManager.Instance != null
            ? LocalizationManager.Instance.Get("score_label")
            : "Рахунок";
        string recordLabel = LocalizationManager.Instance != null
            ? LocalizationManager.Instance.Get("record_label")
            : "Рекорд";
        string newRecordLabel = LocalizationManager.Instance != null
            ? LocalizationManager.Instance.Get("new_record")
            : "НОВИЙ РЕКОРД!";

        string recordNote = _isNewRecordInRun ? $"\n<color=#FFD700>{newRecordLabel}</color>" : "";
        gameOverSummaryText.text = $"{scoreLabel}: {CurrentScore}\n{recordLabel}: {HighScore}{recordNote}";
    }
}