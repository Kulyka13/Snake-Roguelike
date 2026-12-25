using UnityEngine;
using UnityEngine.UI;

public class SettingsMenu : MonoBehaviour
{
    [Header("Панелі")]
    public GameObject settingsPanel;
    public GameObject parentPanel;

    [Header("Повзунки гучності")]
    public Slider musicSlider;
    public Image musicFillImage;
    public Slider sfxSlider;
    public Image sfxFillImage;

    [Header("Підгонка заповнення під бігунок")]
    [Range(0f, 0.5f)] public float minFill = 0.08f;
    [Range(0.5f, 1f)] public float maxFill = 0.92f;

    public bool IsOpen => settingsPanel != null && settingsPanel.activeInHierarchy;

    private void Start()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);

        SyncSlidersWithAudio();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
    }

    private void OnDestroy()
    {
        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(OnMusicSliderChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(OnSfxSliderChanged);
    }

    public void OpenSettings()
    {
        AudioManager.Instance?.PlayClick();

        SetParentVisible(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);

        SyncSlidersWithAudio();
    }

    public void CloseSettings()
    {
        AudioManager.Instance?.PlayClick();

        if (settingsPanel != null) settingsPanel.SetActive(false);
        SetParentVisible(true);
    }

    private void SetParentVisible(bool visible)
    {
        if (parentPanel == null) return;

        CanvasGroup group = parentPanel.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
        else
        {
            parentPanel.SetActive(visible);
        }
    }

    private void SyncSlidersWithAudio()
    {
        float musicVol = AudioManager.Instance != null
            ? AudioManager.Instance.GetMusicVolume()
            : PlayerPrefs.GetFloat("MusicVolume", 0.4f);

        float sfxVol = AudioManager.Instance != null
            ? AudioManager.Instance.GetSfxVolume()
            : PlayerPrefs.GetFloat("SfxVolume", 0.9f);

        if (musicSlider != null) musicSlider.SetValueWithoutNotify(musicVol);
        UpdateFill(musicFillImage, musicVol);

        if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfxVol);
        UpdateFill(sfxFillImage, sfxVol);
    }

    private void OnMusicSliderChanged(float value)
    {
        UpdateFill(musicFillImage, value);
        AudioManager.Instance?.SetMusicVolume(value);
    }

    private void OnSfxSliderChanged(float value)
    {
        UpdateFill(sfxFillImage, value);
        AudioManager.Instance?.SetSfxVolume(value);
    }

    private void UpdateFill(Image fillImage, float value)
    {
        if (fillImage == null) return;
        fillImage.fillAmount = value <= 0.001f ? 0f : Mathf.Lerp(minFill, maxFill, value);
    }

    public void ToggleLanguage() => LocalizationManager.Instance?.ToggleLanguage();
}