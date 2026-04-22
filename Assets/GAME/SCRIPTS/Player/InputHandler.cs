using UnityEngine;

public class InputHandler : MonoBehaviour
{
    public static InputHandler Instance;

    public Joystick joystickMovimiento;
    public Joystick joystickCamara;

    PlayerControls inputs;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(this.gameObject);
        }
        inputs = new PlayerControls();
    }

    private void OnEnable()
    {
        inputs.Enable();
    }

    private void OnDisable()
    {
        inputs.Disable();
    }

    public Vector2 Move()
    {
        if (joystickMovimiento != null && joystickMovimiento.axis != Vector2.zero)
        {
            return joystickMovimiento.axis;
        }
        return inputs.Player.Move.ReadValue<Vector2>();
    }

    public Vector2 Look()
    {
        if (joystickCamara != null && joystickCamara.axis != Vector2.zero)
        {
            return joystickCamara.axis;
        }
        return inputs.Player.Camera.ReadValue<Vector2>();
    }
}
