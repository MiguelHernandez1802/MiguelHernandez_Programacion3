using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private float radialLimit;
    [SerializeField] RectTransform joystick;
    [SerializeField] RectTransform center;
    [SerializeField] private float resetTime;

    public Vector2 axis;

    private Touch currentTouch;
    private int touchState;
    private RectTransform margin;
    private bool onUse;

    private void Start()
    {
        margin = GetComponent<RectTransform>();
    }

    private void Update()
    {
        if (touchState == 1)
        {
            foreach (Touch touch in Input.touches)
            {
                if (!onUse)
                {
                    if (RectTransformUtility.RectangleContainsScreenPoint(margin, touch.position))
                    {
                        currentTouch = touch;
                        break;
                    }
                }
                else
                {
                    if (touch.fingerId == currentTouch.fingerId)
                    {
                        currentTouch = touch;
                        break;
                    }
                }
            }

            switch (currentTouch.phase)
            {
                case TouchPhase.Began:
                    if (!onUse) OnTouchDown();
                    break;
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (onUse) OnTouchDrag();
                    break;
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (onUse) OnTouchUp();
                    break;
            }
        }

        if (!onUse)
        {
            joystick.position = Vector3.Lerp(joystick.position, center.position, resetTime * Time.deltaTime);
        }
    }

    public void OnTouchDown()
    {
        onUse = true;
        joystick.position = currentTouch.position;
        joystick.localPosition = center.localPosition + Vector3.ClampMagnitude(joystick.localPosition - center.localPosition, radialLimit);
    }

    public void OnTouchDrag()
    {
        joystick.position = currentTouch.position;
        Vector3 offset = joystick.localPosition - center.localPosition;
        joystick.localPosition = center.localPosition + Vector3.ClampMagnitude(offset, radialLimit);

        Vector2 inputVector = new Vector2(joystick.localPosition.x - center.localPosition.x, joystick.localPosition.y - center.localPosition.y);
        axis = Vector2.ClampMagnitude(inputVector / radialLimit, 1f);
    }

    public void OnTouchUp()
    {
        onUse = false;
        touchState = 0;
        axis = Vector2.zero;
    }

    public void OnPointerDown(PointerEventData data)
    {
        touchState = 1;
    }
}


