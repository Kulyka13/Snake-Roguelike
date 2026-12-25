using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasScaler))]
public class AdaptiveCanvasScaler : MonoBehaviour
{
    public float referenceAspect = 16f / 9f;
    private CanvasScaler _scaler;
    private int _lastW, _lastH;

    void Awake() { _scaler = GetComponent<CanvasScaler>(); UpdateMatch(); }
    void Update() { if (Screen.width != _lastW || Screen.height != _lastH) UpdateMatch(); }

    void UpdateMatch()
    {
        _lastW = Screen.width;
        _lastH = Screen.height;
        float aspect = (float)Screen.width / Screen.height;
        _scaler.matchWidthOrHeight = aspect < referenceAspect ? 0f : 1f;
    }
}