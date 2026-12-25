using System;
using System.Collections.Generic;
using UnityEngine;

public enum GameLanguage
{
    UA = 0,
    EN = 1
}

[Serializable]
public class LocalizationEntry
{
    public string key;
    public string value;
}

[Serializable]
public class LocalizationTable
{
    public List<LocalizationEntry> entries = new();
}

[DefaultExecutionOrder(-100)]
public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance { get; private set; }

    [Header("Окремі файли локалізації")]
    public TextAsset uaFile;
    public TextAsset enFile;

    public GameLanguage CurrentLanguage { get; private set; } = GameLanguage.EN;
    public event Action OnLanguageChanged;

    private const string LanguageKey = "Mutawyrm_Language";

    private readonly Dictionary<string, string> _uaDict = new();
    private readonly Dictionary<string, string> _enDict = new();
    private readonly Dictionary<string, string> _uaTextToKey = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadFile(uaFile, _uaDict, isUkrainian: true);
        LoadFile(enFile, _enDict, isUkrainian: false);

        int saved = PlayerPrefs.GetInt(LanguageKey, (int)GameLanguage.EN);
        CurrentLanguage = (GameLanguage)Mathf.Clamp(saved, 0, 1);
    }

    private void Start()
    {
        OnLanguageChanged?.Invoke();
    }

    private void LoadFile(TextAsset file, Dictionary<string, string> target, bool isUkrainian)
    {
        target.Clear();
        if (isUkrainian) _uaTextToKey.Clear();

        if (file == null)
        {
            Debug.LogWarning($"LocalizationManager: не призначено файл для {(isUkrainian ? "UA" : "EN")}!");
            return;
        }

        LocalizationTable table = JsonUtility.FromJson<LocalizationTable>(file.text);
        if (table == null || table.entries == null) return;

        foreach (var entry in table.entries)
        {
            if (string.IsNullOrEmpty(entry.key)) continue;

            target[entry.key] = entry.value;

            if (isUkrainian && !string.IsNullOrEmpty(entry.value))
                _uaTextToKey[entry.value.Trim()] = entry.key;
        }
    }

    public string Get(string key)
    {
        var dict = CurrentLanguage == GameLanguage.UA ? _uaDict : _enDict;
        if (dict.TryGetValue(key, out var text))
            return text;

        // Якщо перекладу немає — повертаємо український варіант або сам ключ
        return _uaDict.TryGetValue(key, out var fallback) ? fallback : key;
    }

    public string TranslateByUkrainian(string uaText)
    {
        if (CurrentLanguage == GameLanguage.UA || string.IsNullOrEmpty(uaText))
            return uaText;

        if (_uaTextToKey.TryGetValue(uaText.Trim(), out var key) && _enDict.TryGetValue(key, out var enText))
            return enText;

        return uaText;
    }

    public void ToggleLanguage()
    {
        AudioManager.Instance?.PlayClick();
        SetLanguage(CurrentLanguage == GameLanguage.UA ? GameLanguage.EN : GameLanguage.UA);
    }

    public void SetLanguage(GameLanguage language)
    {
        CurrentLanguage = language;
        PlayerPrefs.SetInt(LanguageKey, (int)CurrentLanguage);
        PlayerPrefs.Save();
        OnLanguageChanged?.Invoke();
    }
}