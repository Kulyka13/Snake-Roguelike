using System.Collections.Generic;
using TMPro; 
using UnityEngine;
using UnityEngine.UI;

public class ModifierSelectionUI : MonoBehaviour
{
    [Header("UI Елементи")]
    public GameObject selectionPanel; 
    public Button[] choiceButtons;    
    public Image[] iconImages;        
    public TMP_Text[] titleTexts;    
    public TMP_Text[] descTexts;      

    public ScoreManager scoreManager;
    private SnakeMovement _targetSnake;
    private List<SnakeModifier> _currentChoices = new List<SnakeModifier>();

    void Start()
    {
        if (selectionPanel != null)
        {
            selectionPanel.SetActive(false);
        }
    }

    public void ShowChoices(List<SnakeModifier> allModifiers, SnakeMovement snake)
    {
        if (scoreManager != null) scoreManager.SetHudVisible(false);
        if (allModifiers == null || allModifiers.Count == 0)
        {
            Debug.LogError("ModifierSelectionUI: список модифікаторів порожній!");
            return;
        }

        if (selectionPanel == null)
        {
            Debug.LogError("ModifierSelectionUI: поле selectionPanel не призначено!");
            return;
        }

        _targetSnake = snake;
        _currentChoices.Clear();

        List<SnakeModifier> pool = new List<SnakeModifier>();
        foreach (var mod in allModifiers)
        {
            if (mod != null && mod.CanBeOffered(snake))
            {
                pool.Add(mod);
            }
        }
        int choicesCount = Mathf.Min(3, pool.Count);

        for (int i = 0; i < choicesCount; i++)
        {
            int randIndex = Random.Range(0, pool.Count);
            _currentChoices.Add(pool[randIndex]);
            pool.RemoveAt(randIndex);
        }

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            if (choiceButtons[i] == null)
            {
                Debug.LogError($"ModifierSelectionUI: кнопка під індексом {i} не прив'язана в інспекторі!");
                continue;
            }

            if (i < _currentChoices.Count)
            {
                choiceButtons[i].gameObject.SetActive(true);

                if (i < iconImages.Length && iconImages[i] != null)
                {
                    iconImages[i].sprite = _currentChoices[i].icon;
                    iconImages[i].enabled = _currentChoices[i].icon != null;
                }

                string id = _currentChoices[i].localizationId;

                if (i < titleTexts.Length && titleTexts[i] != null)
                {
                    titleTexts[i].text = LocalizationManager.Instance != null
                        ? LocalizationManager.Instance.Get($"mod_{id}_title")
                        : id;
                }

                if (i < descTexts.Length && descTexts[i] != null)
                {
                    descTexts[i].text = LocalizationManager.Instance != null
                        ? LocalizationManager.Instance.Get($"mod_{id}_desc")
                        : "";
                }

                int choiceIndex = i;
                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].onClick.AddListener(() => SelectModifier(choiceIndex));
            }
            else
            {
                choiceButtons[i].gameObject.SetActive(false);
            }
        }

        selectionPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void SelectModifier(int index)
    {
        if (scoreManager != null) scoreManager.SetHudVisible(true);
        if (_targetSnake != null && index >= 0 && index < _currentChoices.Count)
        {
            _currentChoices[index].Apply(_targetSnake);
        }

        selectionPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}