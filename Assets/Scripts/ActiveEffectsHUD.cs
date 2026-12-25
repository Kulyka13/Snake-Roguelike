using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ActiveEffectsHUD : MonoBehaviour
{
    [Header("Посилання")]
    public SnakeEffectsManager effects;
    public Transform container;        // Об'єкт із HorizontalLayoutGroup
    public GameObject badgePrefab;     // Префаб плашки (Image + TMP_Text)

    [Header("Іконки ефектів (можна взяти ті самі, що в ScriptableObject)")]
    public Sprite magnetIcon;
    public Sprite shieldIcon;
    public Sprite ghostIcon;
    public Sprite inversionIcon;
    public Sprite bulletTimeIcon;
    public Sprite uroborosIcon;
    public Sprite dashIcon;

    private class EffectSlot
    {
        public GameObject root;
        public TMP_Text label;
    }

    private EffectSlot _magnetSlot;
    private EffectSlot _shieldSlot;
    private EffectSlot _ghostSlot;
    private EffectSlot _inversionSlot;
    private EffectSlot _bulletTimeSlot;
    private EffectSlot _uroborosSlot;
    private EffectSlot _dashSlot;

    void Start()
    {
        if (effects == null)
            effects = FindAnyObjectByType<SnakeEffectsManager>();

        _magnetSlot = CreateSlot(magnetIcon);
        _shieldSlot = CreateSlot(shieldIcon);
        _ghostSlot = CreateSlot(ghostIcon);
        _inversionSlot = CreateSlot(inversionIcon);
        _bulletTimeSlot = CreateSlot(bulletTimeIcon);
        _uroborosSlot = CreateSlot(uroborosIcon);
        _dashSlot = CreateSlot(dashIcon);
    }

    private EffectSlot CreateSlot(Sprite icon)
    {
        if (badgePrefab == null || container == null) return null;

        GameObject obj = Instantiate(badgePrefab, container);
        Image img = obj.GetComponentInChildren<Image>();
        if (img != null && icon != null)
        {
            img.sprite = icon;
            img.preserveAspect = true;
        }

        TMP_Text txt = obj.GetComponentInChildren<TMP_Text>();
        obj.SetActive(false);

        return new EffectSlot { root = obj, label = txt };
    }

    void Update()
    {
        if (effects == null) return;

        UpdateTimerSlot(_magnetSlot, effects.magnetTime);
        UpdateTimerSlot(_shieldSlot, effects.shieldTime);
        UpdateTimerSlot(_ghostSlot, effects.ghostTime);
        UpdateTimerSlot(_inversionSlot, effects.inversionTime);
        UpdateTimerSlot(_bulletTimeSlot, effects.bulletTime);

        // Заряди Уробороса
        if (_uroborosSlot != null)
        {
            bool active = effects.HasUroboros;
            _uroborosSlot.root.SetActive(active);
            if (active && _uroborosSlot.label != null)
                _uroborosSlot.label.text = $"x{effects.uroborosCharges}";
        }

        // Здібність Ривка (готовий або перезарядка)
        if (_dashSlot != null)
        {
            bool active = effects.hasDashAbility;
            _dashSlot.root.SetActive(active);
            if (active && _dashSlot.label != null)
            {
                _dashSlot.label.text = effects.dashCooldownTimer > 0f
                    ? $"{effects.dashCooldownTimer:0.0}{GetSecUnit()}"
                    : "OK";
            }
        }
    }

    private void UpdateTimerSlot(EffectSlot slot, float timeRemaining)
    {
        if (slot == null) return;

        bool active = timeRemaining > 0f;
        slot.root.SetActive(active);
        if (active && slot.label != null)
        {
            slot.label.text = $"{timeRemaining:0.0}{GetSecUnit()}";
        }
    }

    private string GetSecUnit()
    {
        return LocalizationManager.Instance != null
            ? LocalizationManager.Instance.Get("sec_short")
            : "с";
    }
}