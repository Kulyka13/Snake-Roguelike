using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class SwipeInput : MonoBehaviour
{
    [Header("References")]
    public SnakeMovement snake;

    [Header("Swipe Settings")]
    public bool enableSwipeInput = true;
    [Min(1f)]
    public float minSwipeDistance = 40f;
    public bool allowMouseSwipeInEditor = true;

    [Header("Double Tap Dash Settings")]
    public bool enableDoubleTapDash = true;
    [Min(0.1f)]
    public float doubleTapMaxDelay = 0.3f;
    [Min(0.05f)]
    public float maxTapDuration = 0.25f;

    private bool _isTouchActive = false;
    private int _activeTouchId = -1;
    private Vector2 _swipeStartPos;
    private float _touchStartTime;
    private bool _touchMovedAsSwipe = false;

    private float _lastTapTime = -999f;

#if UNITY_EDITOR
    private bool _isMouseActive = false;
    private Vector2 _mouseSwipeStartPos;
    private float _mouseStartTime;
    private bool _mouseMovedAsSwipe = false;
#endif

    private void Awake()
    {
        if (snake == null)
        {
            snake = GetComponent<SnakeMovement>();
        }
    }

    private void OnDisable()
    {
        ResetActiveSwipes();
    }

    private void Update()
    {
        if (!enableSwipeInput || snake == null || snake.IsDead || Time.timeScale == 0f)
        {
            ResetActiveSwipes();
            return;
        }

        bool touchHandled = ProcessTouchInput();

#if UNITY_EDITOR
        if (allowMouseSwipeInEditor && !touchHandled)
        {
            ProcessMouseInput();
        }
        else if (touchHandled)
        {
            _isMouseActive = false;
        }
#endif
    }

    private bool ProcessTouchInput()
    {
        if (Touchscreen.current == null)
        {
            ResetTouch();
            return false;
        }

        var touches = Touchscreen.current.touches;
        bool hasAnyActiveTouch = false;

        if (_isTouchActive)
        {
            bool foundTrackedTouch = false;

            for (int i = 0; i < touches.Count; i++)
            {
                var touch = touches[i];
                if (touch.touchId.ReadValue() != _activeTouchId) continue;

                foundTrackedTouch = true;
                hasAnyActiveTouch = true;
                TouchPhase phase = touch.phase.ReadValue();

                if (phase == TouchPhase.Ended)
                {
                    Vector2 endPos = touch.position.ReadValue();
                    if (!_touchMovedAsSwipe && EvaluateSwipe(endPos, ref _swipeStartPos))
                    {
                        _touchMovedAsSwipe = true;
                    }
                    else if (!_touchMovedAsSwipe)
                    {
                        HandleTapEnded(_touchStartTime);
                    }

                    ResetTouch();
                    return true;
                }

                if (phase == TouchPhase.Canceled || phase == TouchPhase.None)
                {
                    ResetTouch();
                    return true;
                }

                if (phase == TouchPhase.Moved)
                {
                    if (EvaluateSwipe(touch.position.ReadValue(), ref _swipeStartPos))
                    {
                        _touchMovedAsSwipe = true;
                    }
                }

                return true;
            }

            if (!foundTrackedTouch)
            {
                ResetTouch();
            }
        }

        for (int i = 0; i < touches.Count; i++)
        {
            var touch = touches[i];
            TouchPhase phase = touch.phase.ReadValue();

            if (phase == TouchPhase.Began || phase == TouchPhase.Moved || phase == TouchPhase.Stationary)
            {
                hasAnyActiveTouch = true;
            }

            if (phase != TouchPhase.Began) continue;

            int touchId = touch.touchId.ReadValue();
            if (IsPointerOverUI(touchId)) continue;

            _isTouchActive = true;
            _activeTouchId = touchId;
            _swipeStartPos = touch.position.ReadValue();
            _touchStartTime = Time.unscaledTime;
            _touchMovedAsSwipe = false;
            return true;
        }

        return hasAnyActiveTouch;
    }

#if UNITY_EDITOR
    private void ProcessMouseInput()
    {
        if (Mouse.current == null)
        {
            _isMouseActive = false;
            return;
        }

        var leftButton = Mouse.current.leftButton;

        if (leftButton.wasPressedThisFrame)
        {
            if (IsPointerOverUI(-1))
            {
                _isMouseActive = false;
                return;
            }

            _isMouseActive = true;
            _mouseSwipeStartPos = Mouse.current.position.ReadValue();
            _mouseStartTime = Time.unscaledTime;
            _mouseMovedAsSwipe = false;
            return;
        }

        if (!_isMouseActive) return;

        Vector2 currentPos = Mouse.current.position.ReadValue();

        if (!leftButton.isPressed || leftButton.wasReleasedThisFrame)
        {
            if (!_mouseMovedAsSwipe && EvaluateSwipe(currentPos, ref _mouseSwipeStartPos))
            {
                _mouseMovedAsSwipe = true;
            }
            else if (!_mouseMovedAsSwipe)
            {
                HandleTapEnded(_mouseStartTime);
            }

            _isMouseActive = false;
            return;
        }

        if (EvaluateSwipe(currentPos, ref _mouseSwipeStartPos))
        {
            _mouseMovedAsSwipe = true;
        }
    }
#endif

    private bool EvaluateSwipe(Vector2 currentPos, ref Vector2 startPos)
    {
        Vector2 delta = currentPos - startPos;
        if (delta.sqrMagnitude < minSwipeDistance * minSwipeDistance) return false;

        Vector2Int direction;
        if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
        {
            direction = delta.x > 0f ? Vector2Int.right : Vector2Int.left;
        }
        else
        {
            direction = delta.y > 0f ? Vector2Int.up : Vector2Int.down;
        }

        snake.RequestDirection(direction);
        startPos = currentPos;
        return true;
    }

    private void HandleTapEnded(float tapStartTime)
    {
        if (!enableDoubleTapDash) return;

        float now = Time.unscaledTime;
        if (now - tapStartTime > maxTapDuration) return;

        if (now - _lastTapTime <= doubleTapMaxDelay)
        {
            _lastTapTime = -999f;
            snake.RequestDash();
        }
        else
        {
            _lastTapTime = now;
        }
    }

    private bool IsPointerOverUI(int pointerId)
    {
        if (EventSystem.current == null) return false;
        return pointerId < 0
            ? EventSystem.current.IsPointerOverGameObject()
            : EventSystem.current.IsPointerOverGameObject(pointerId);
    }

    private void ResetTouch()
    {
        _isTouchActive = false;
        _activeTouchId = -1;
        _touchMovedAsSwipe = false;
    }

    private void ResetActiveSwipes()
    {
        ResetTouch();
        _lastTapTime = -999f;
#if UNITY_EDITOR
        _isMouseActive = false;
        _mouseMovedAsSwipe = false;
#endif
    }
}
