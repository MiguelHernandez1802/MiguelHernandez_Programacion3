using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Gravity))]
public class Movement : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 5;
    [SerializeField] private Device device;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (device == Device.Desktop)
        {
            DesktopMove();
        }
        else if (device == Device.Mobile)
        {
            MobileMove();
        }
    }

    public void DesktopMove()
    {
        Vector2 input = InputHandler.Instance.Move();
        Vector3 direction = (transform.right * input.x) + (transform.forward * input.y);

        rb.linearVelocity = new Vector3(
            direction.x * Time.deltaTime * (walkSpeed * 100),
            0,
            direction.z * Time.deltaTime * (walkSpeed * 100)
        );
    }

    public void MobileMove()
    {
        Vector2 input = InputHandler.Instance.Move();
        Vector3 direction = (transform.right * input.x) + (transform.forward * input.y);

        rb.linearVelocity = new Vector3(
            direction.x * Time.deltaTime * (walkSpeed * 100),
            0,
            direction.z * Time.deltaTime * (walkSpeed * 100)
        );
    }

    public enum Device
    {
        Desktop, Mobile
    }

    public void AumentarVelocidad(float cantidad)
    {
        walkSpeed += cantidad;
    }
}