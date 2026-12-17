using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    public float moveSpeed = 3f;
    public float turnSpeed = 120f;
    public float mouseSensitivity = 0.1f;
    public float gravity = -9.81f;

    CharacterController controller;
    Transform cam;
    float pitch;
    float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        cam = GetComponentInChildren<Camera>().transform;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        // Look with the mouse
        Vector2 look = mouse.delta.ReadValue() * mouseSensitivity;
        transform.Rotate(0f, look.x, 0f);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // Turn with left and right arrows
        float turn = (keyboard.rightArrowKey.isPressed ? 1f : 0f) - (keyboard.leftArrowKey.isPressed ? 1f : 0f);
        transform.Rotate(0f, turn * turnSpeed * Time.deltaTime, 0f);

        // Walk with W/S or up/down arrows
        float z = ((keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) ? 1f : 0f)
                - ((keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) ? 1f : 0f);

        // Step sideways with A/D
        float x = (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f);

        Vector3 dir = transform.forward * z + transform.right * x;
        if (dir.magnitude > 1f) dir.Normalize();
        Vector3 move = dir * moveSpeed;

        // Gravity
        if (controller.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        controller.Move(move * Time.deltaTime);
    }
}