using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [Header("Configuración")]
    public Camera camaraJugador;
    public float sensibilidad = 100f;
    public float limiteAnguloX = 85f;

    private float rotacionX = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        Vector2 inputMirar = InputHandler.Instance.Look();

        float mouseX = inputMirar.x * sensibilidad * Time.deltaTime;
        float mouseY = inputMirar.y * sensibilidad * Time.deltaTime;

        rotacionX -= mouseY;
        rotacionX = Mathf.Clamp(rotacionX, -limiteAnguloX, limiteAnguloX);

        if (camaraJugador != null)
        {
            camaraJugador.transform.localRotation = Quaternion.Euler(rotacionX, 0f, 0f);
        }

        transform.Rotate(Vector3.up * mouseX);
    }
}
