using UnityEngine;

public class FpsCounter : MonoBehaviour
{
    [SerializeField] private float updateInterval = 0.25f;

    private float _accum;
    private int _frames;
    private float _timeLeft;
    private string _text = "FPS: --";
    private GUIStyle _style;

    void Awake()
    {
        _timeLeft = updateInterval;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        _timeLeft -= dt;
        _accum += 1f / Mathf.Max(dt, 0.0001f);
        _frames++;

        if (_timeLeft <= 0f)
        {
            float fps = _accum / _frames;
            _text = $"FPS: {Mathf.RoundToInt(fps)}";
            _timeLeft = updateInterval;
            _accum = 0f;
            _frames = 0;
        }
    }

    void OnGUI()
    {
        if (_style == null)
        {
            _style = new GUIStyle(GUI.skin.label)
            {
                fontSize = Mathf.Max(20, Screen.height / 32),
                fontStyle = FontStyle.Bold
            };
            _style.normal.textColor = Color.white;
        }

        // Тінь для читабельності на будь-якому фоні
        GUI.color = Color.black;
        GUI.Label(new Rect(14, 14, 240, 60), _text, _style);
        GUI.color = Color.white;
        GUI.Label(new Rect(12, 12, 240, 60), _text, _style);
    }
}