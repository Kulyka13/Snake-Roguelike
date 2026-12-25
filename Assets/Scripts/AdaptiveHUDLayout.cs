using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class AdaptiveHUDLayout : MonoBehaviour
{
    [Header("Поріг перемикання (ширина / висота)")]
    public float aspectThreshold = 1.5f; // >= 1.5 -> справа; < 1.5 (4:3) -> зверху

    [Header("Розміри панелі HUD")]
    public float rightPanelWidth = 250f;
    public float topPanelHeight = 110f;

    [Header("Відступи між елементами")]
    public float verticalSpacing = 20f;
    public float horizontalSpacing = 60f;
    public float topPadding = 15f;
    public float leftPadding = 20f;
    public float rightPadding = 15f;

    private RectTransform _rect;
    private int _lastW, _lastH;
    private int _lastEffectCount;

    [Header("Контейнер активних ефектів")]
    public RectTransform effectHUD;
    public float effectSpacing = 12f;

    private void LayoutEffects(bool isHorizontal)
    {
        if (effectHUD == null) return;

        float offset = 0f;
        for (int i = 0; i < effectHUD.childCount; i++)
        {
            var icon = effectHUD.GetChild(i) as RectTransform;
            if (icon == null || !icon.gameObject.activeSelf) continue;

            if (isHorizontal)
            {
                // На 4:3 — іконки ефектів в рядок зліва направо
                icon.anchorMin = new Vector2(0f, 0.5f);
                icon.anchorMax = new Vector2(0f, 0.5f);
                icon.pivot = new Vector2(0f, 0.5f);
                icon.anchoredPosition = new Vector2(offset, 0f);
                offset += icon.rect.width + effectSpacing;
            }
            else
            {
                // На 16:9+ — іконки ефектів стовпчиком зверху вниз
                icon.anchorMin = new Vector2(1f, 1f);
                icon.anchorMax = new Vector2(1f, 1f);
                icon.pivot = new Vector2(1f, 1f);
                icon.anchoredPosition = new Vector2(0f, -offset);
                offset += icon.rect.height + effectSpacing;
            }
        }
    }
    void Awake()
    {
        _rect = GetComponent<RectTransform>();
        ApplyLayout();
    }

    void Update()
    {
        int currentEffects = GetActiveEffectCount();
        if (Screen.width != _lastW || Screen.height != _lastH || currentEffects != _lastEffectCount)
        {
            _lastEffectCount = currentEffects;
            ApplyLayout();
        }
    }

    private int GetActiveEffectCount()
    {
        if (effectHUD == null) return 0;
        int count = 0;
        for (int i = 0; i < effectHUD.childCount; i++)
            if (effectHUD.GetChild(i).gameObject.activeSelf) count++;
        return count;
    }

    void OnTransformChildrenChanged()
    {
        if (_rect != null) ApplyLayout();
    }

    private void ApplyLayout()
    {
        _lastW = Screen.width;
        _lastH = Screen.height;

        float aspect = (float)Screen.width / Screen.height;
        bool isHorizontal = aspect < aspectThreshold;

        if (isHorizontal)
        {
            // Горизонтальний HUD зверху (для 4:3, 1:1) — вирівнювання по лівому краю
            _rect.anchorMin = new Vector2(0f, 1f);
            _rect.anchorMax = new Vector2(1f, 1f);
            _rect.pivot = new Vector2(0.5f, 1f);
            _rect.anchoredPosition = Vector2.zero;
            _rect.sizeDelta = new Vector2(0f, topPanelHeight);

            float currentX = leftPadding;
            for (int i = 0; i < transform.childCount; i++)
            {
                if (!transform.GetChild(i).gameObject.activeSelf) continue;
                var child = transform.GetChild(i) as RectTransform;
                if (child == null) continue;

                child.anchorMin = new Vector2(0f, 0.5f);
                child.anchorMax = new Vector2(0f, 0.5f);
                child.pivot = new Vector2(0f, 0.5f);

                child.anchoredPosition = new Vector2(currentX, 0f);
                currentX += child.rect.width + horizontalSpacing;
            }
        }
        else
        {
            // Вертикальний HUD справа (для 16:9, 21:9, 32:9)
            _rect.anchorMin = new Vector2(1f, 0f);
            _rect.anchorMax = new Vector2(1f, 1f);
            _rect.pivot = new Vector2(1f, 0.5f);
            _rect.anchoredPosition = Vector2.zero;
            _rect.sizeDelta = new Vector2(rightPanelWidth, 0f);

            float currentY = -topPadding;
            for (int i = 0; i < transform.childCount; i++)
            {
                if (!transform.GetChild(i).gameObject.activeSelf) continue;
                var child = transform.GetChild(i) as RectTransform;
                if (child == null) continue;

                child.anchorMin = new Vector2(1f, 1f);
                child.anchorMax = new Vector2(1f, 1f);
                child.pivot = new Vector2(1f, 1f);

                child.anchoredPosition = new Vector2(-rightPadding, currentY);
                currentY -= child.rect.height + verticalSpacing;
            }
        }
        LayoutEffects(isHorizontal);
    }
}