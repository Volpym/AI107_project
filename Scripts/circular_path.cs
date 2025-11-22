using UnityEngine;
using UnityEngine.InputSystem; 
public class Target : MonoBehaviour
{
    [Header("Movement Mode")]
    public bool useKeyboardControl = false; 

    [Header("Radius (Circular Path)")]
    [Range(0f, 10f)]
    public float radius = 2.0f;

    [Header("Speed")]
    [Range(0f, 4f)]
    public float speed = 1.0f;

    public Vector3 center = Vector3.zero; 
    public Vector3 manualVelocity;      

    private float angle = 0f;
    private Vector3 lastPosition;

    [Header("Keyboard Control")]
    public float keyboardSpeed = 5f;

    void Start()
    {
        lastPosition = transform.position;
    }

    void Update()
    {
        if (useKeyboardControl)
        {
            HandleKeyboardMovement();
        }
        else
        {
            HandleCircularPath();
        }
    }

    void HandleCircularPath()
    {
        angle += speed * Time.deltaTime;
        float x = Mathf.Cos(angle) * radius;
        float z = Mathf.Sin(angle) * radius;

        Vector3 newPos = center + new Vector3(x, 0, z);
        Vector3 direction = newPos - transform.position;

        manualVelocity = (newPos - lastPosition) / Time.deltaTime;
        lastPosition = newPos;

        if (direction != Vector3.zero)
        {
            float angleDeg = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, angleDeg, 0);
        }

        transform.position = newPos;
    }

    void HandleKeyboardMovement()
    {
        Vector3 movement = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) movement += Vector3.forward;
        if (Keyboard.current.sKey.isPressed) movement += Vector3.back;
        if (Keyboard.current.aKey.isPressed) movement += Vector3.left;
        if (Keyboard.current.dKey.isPressed) movement += Vector3.right;

        if (movement != Vector3.zero)
        {
            movement = movement.normalized * keyboardSpeed * Time.deltaTime;
            transform.position += movement;

            // Rotate toward movement direction
            float angleDeg = Mathf.Atan2(movement.x, movement.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, angleDeg, 0);
        }

        // Velocity calculation
        manualVelocity = (transform.position - lastPosition) / Time.deltaTime;
        lastPosition = transform.position;
    }
}
