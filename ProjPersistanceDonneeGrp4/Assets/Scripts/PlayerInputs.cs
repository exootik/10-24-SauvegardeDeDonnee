using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputs : MonoBehaviour
{
    public float mouseSensitivity = 0.1f;
    float xRotation = 0;
    float yRotation = 0;

    private CharacterController controller;
    public Camera playerCamera;

    public float speed = 5f;
    public float gravity = 9.81f * 2;
    public float jumpHeight = 2f;
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundLayerMask;

    Vector3 velocity;
    bool isGrounded;
    bool isMoving;

    private Vector3 lastPosition = new Vector3(0, 0, 0);

    void Start()
    {
        controller = GetComponent<CharacterController>();

        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement();
        HandleGravityAndJump();
        CheckMovement();
    }

    void HandleMouseLook()
    {
        Vector2 look = Mouse.current.delta.ReadValue() * mouseSensitivity;

        yRotation += look.x;
        transform.localRotation = Quaternion.Euler(0f, yRotation, 0f);

        xRotation -= look.y;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        if (playerCamera != null)
            playerCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
    }

    void HandleMovement()
    {
        Vector2 moveInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed) moveInput.y += 1; // Z
        if (Keyboard.current.sKey.isPressed) moveInput.y -= 1; // S
        if (Keyboard.current.aKey.isPressed) moveInput.x -= 1; // Q
        if (Keyboard.current.dKey.isPressed) moveInput.x += 1; // D

        if (moveInput.magnitude > 1)
            moveInput.Normalize();

        Vector3 move = (transform.right * moveInput.x + transform.forward * moveInput.y);
        controller.Move(move * speed * Time.deltaTime);
    }

    void HandleGravityAndJump()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundLayerMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * 2f * gravity);
        }

        velocity.y -= gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void CheckMovement()
    {
        if (lastPosition != gameObject.transform.position && isGrounded)
        {
            isMoving = true;
            lastPosition = gameObject.transform.position;
        }
        else
        {
            isMoving = false;
        }
    }
}