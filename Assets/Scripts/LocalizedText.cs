using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedText : MonoBehaviour
{
    public string key;
    private TMP_Text _text;

    private void Awake()
    {
        _text = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        Subscribe();
        UpdateText();
    }

    private void Start()
    {
        Subscribe();
        UpdateText();
    }

    private void OnDisable()
    {
        if (LocalizationManager.Instance != null)
            LocalizationManager.Instance.OnLanguageChanged -= UpdateText;
    }

    private void Subscribe()
    {
        if (LocalizationManager.Instance == null) return;
        LocalizationManager.Instance.OnLanguageChanged -= UpdateText;
        LocalizationManager.Instance.OnLanguageChanged += UpdateText;
    }

    public void UpdateText()
    {
        if (_text != null && LocalizationManager.Instance != null && !string.IsNullOrEmpty(key))
            _text.text = LocalizationManager.Instance.Get(key);
    }
}