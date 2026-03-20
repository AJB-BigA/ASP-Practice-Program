using UnityEditor.Callbacks;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{

    public float mouseSensitivity = 3f;

    public int frameSkipped = 60;

    public int speed = 0;

    Rigidbody rb;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {

        // Mouse controls up/down/left/right

        if(frameSkipped < 0)
        {
            frameSkipped--;
            return;
        }

        Vector3 forward = transform.forward * speed * Time.fixedDeltaTime;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        float moveX = mouseDelta.x * mouseSensitivity * Time.fixedDeltaTime;
        float moveY = mouseDelta.y * mouseSensitivity * Time.fixedDeltaTime;
        Vector3 mouseMove = transform.right * moveX + transform.up * moveY;

        rb.MovePosition(rb.position + forward + mouseMove);
    }
}
