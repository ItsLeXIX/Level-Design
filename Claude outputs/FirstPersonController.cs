using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerInput))]
public class FirstPersonController : MonoBehaviour
{
    public Transform cameraTransform;
    public float moveSpeed = 3f;
    public float lookSensitivity = 0.1f;
    public float gravity = -9.81f;

    private CharacterController controller;
    private Vector2 moveInput;
    private Vector2 lookInput;
    private float verticalVelocity;
    private float cameraPitch;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Hide the mouse cursor and keep it in the game window
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Called by the Player Input component when the "Move" action changes
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // Called by the Player Input component when the "Look" action changes
    void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }

    void Update()
    {
        // Look: left/right turns the whole player, up/down tilts only the camera
        Vector2 look = lookInput * lookSensitivity;
        transform.Rotate(0f, look.x, 0f);
        cameraPitch = Mathf.Clamp(cameraPitch - look.y, -80f, 80f);
        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);

        // Move: relative to where the player is facing
        Vector3 velocity = (transform.right * moveInput.x + transform.forward * moveInput.y) * moveSpeed;

        // Gravity: keeps the player on the floor
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        verticalVelocity += gravity * Time.deltaTime;
        velocity.y = verticalVelocity;

        controller.Move(velocity * Time.deltaTime);
    }
}
