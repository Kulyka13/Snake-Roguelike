using System.Collections.Generic;
using UnityEngine;

public class PlayfieldFrame : MonoBehaviour
{
    [Header("Межі сітки (як у спавнері/змійці)")]
    public Vector2Int minBounds = new Vector2Int(-10, -5);
    public Vector2Int maxBounds = new Vector2Int(10, 5);
    public float gridSize = 1f;

    [Header("Візуал затемнення")]
    public Sprite squareSprite;
    public Color dimColor = new Color(0f, 0.08f, 0f, 0.65f);
    public int sortingOrder = 5; // Вище за траву, нижче за змійку/яблука/UI
    public float borderThickness = 40f; // Наскільки далеко тягнути затемнення (вистачить і для 32:9)

    [Header("Камера (необов'язково)")]
    public bool centerCameraOnStart = true;
    [Header("Автопідгін камери")]
    public float baseOrthoSize = 5.5f; // твій поточний Orthographic Size у камері

    [Header("Макс. зміщення поля вліво для HUD (у тайлах)")]
    public float hudSideWidth = 3f; // для 16:9 якраз ~2.5-3 тайли
    private int _lastW, _lastH;
    private readonly List<GameObject> _panels = new List<GameObject>();
    private bool _panelsVisible = true;

    void Update()
    {
        if (Screen.width != _lastW || Screen.height != _lastH)
            FitCameraToPlayfield();
    }

    private void FitCameraToPlayfield()
    {
        _lastW = Screen.width;
        _lastH = Screen.height;

        Camera cam = Camera.main;
        if (cam == null) return;

        float fieldWidth = (maxBounds.x - minBounds.x + 1f) * gridSize;
        float fieldHeight = (maxBounds.y - minBounds.y + 1f) * gridSize;
        float centerX = (minBounds.x + maxBounds.x) * 0.5f * gridSize;
        float centerY = (minBounds.y + maxBounds.y) * 0.5f * gridSize;

        float screenAspect = (float)Screen.width / Screen.height;
        float sizeByHeight = fieldHeight * 0.5f;
        float sizeByWidth = (fieldWidth / screenAspect) * 0.5f;

        float orthoSize = Mathf.Max(baseOrthoSize, sizeByHeight, sizeByWidth);
        cam.orthographicSize = orthoSize;

        float viewH = orthoSize * 2f;
        float viewW = viewH * screenAspect;

        // всередині FitCameraToPlayfield():
        float extraW = Mathf.Max(0f, viewW - fieldWidth);
        float extraH = Mathf.Max(0f, viewH - fieldHeight);

        // На 16:9 увесь extraW йде направо (одна смуга).
        // На 21:9 / 32:9 направо йде тільки hudSideWidth, а решта ділиться порівну (поле не в куті).
        float shiftX = Mathf.Min(extraW, hudSideWidth * gridSize) * 0.5f;
        float shiftY = extraH * 0.5f; // на 4:3 увесь extraH залишається зверху

        cam.transform.position = new Vector3(
            centerX + shiftX,
            centerY + shiftY,
            cam.transform.position.z
        );
    }

    void Start()
    {
        // Реальні краї клітинок із урахуванням половини розміру клітинки
        float left = (minBounds.x - 0.5f) * gridSize;
        float right = (maxBounds.x + 0.5f) * gridSize;
        float bottom = (minBounds.y - 0.5f) * gridSize;
        float top = (maxBounds.y + 0.5f) * gridSize;

        float width = right - left;
        float height = top - bottom;
        float centerX = (left + right) * 0.5f;
        float centerY = (bottom + top) * 0.5f;

        if (centerCameraOnStart && Camera.main != null)
        {
            Vector3 camPos = Camera.main.transform.position;
            Camera.main.transform.position = new Vector3(centerX, centerY, camPos.z);
        }

        // 4 прямокутники затемнення за межами ігрового поля
        CreatePanel("Dim_Left", left - borderThickness * 0.5f, centerY, borderThickness, height + borderThickness * 2f);
        CreatePanel("Dim_Right", right + borderThickness * 0.5f, centerY, borderThickness, height + borderThickness * 2f);
        CreatePanel("Dim_Top", centerX, top + borderThickness * 0.5f, width, borderThickness);
        CreatePanel("Dim_Bottom", centerX, bottom - borderThickness * 0.5f, width, borderThickness);
    }

    public void SetPanelsVisible(bool visible)
    {
        _panelsVisible = visible;
        for (int i = 0; i < _panels.Count; i++)
        {
            if (_panels[i] != null)
                _panels[i].SetActive(visible);
        }
    }

    private void CreatePanel(string name, float x, float y, float w, float h)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(transform, false);
        panel.transform.position = new Vector3(x, y, 0f);
        panel.transform.localScale = new Vector3(w, h, 1f);

        var sr = panel.AddComponent<SpriteRenderer>();
        sr.sprite = squareSprite;
        sr.color = dimColor;
        sr.sortingOrder = sortingOrder;

        panel.SetActive(_panelsVisible);
        _panels.Add(panel);
    }
}