using UnityEngine;
using UnityEngine.InputSystem;

public class MARS_PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 0.5f;

    [Header("Camera")]
    public Transform playerCamera;
    public float mouseSensitivity = 0.15f;

    private CharacterController controller;
    private float verticalRotation = 0f;

    private bool canInteract = false;
    private bool interactionMode = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        CheckInteractionKey();

        if (interactionMode)
            return;

        MovePlayer();
        LookAround();
    }

    public void SetRoverNearby(bool nearby)
    {
        canInteract = nearby;

        if (!nearby && interactionMode)
        {
            interactionMode = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void CheckInteractionKey()
    {
        if (Keyboard.current == null)
            return;

        if (!Keyboard.current.eKey.wasPressedThisFrame)
            return;

        if (interactionMode)
        {
            interactionMode = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else if (canInteract)
        {
            interactionMode = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void MovePlayer()
    {
        Vector2 movement = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) movement.y += 1;
            if (Keyboard.current.sKey.isPressed) movement.y -= 1;
            if (Keyboard.current.dKey.isPressed) movement.x += 1;
            if (Keyboard.current.aKey.isPressed) movement.x -= 1;
        }

        Vector3 direction =
            transform.right * movement.x +
            transform.forward * movement.y;

        controller.SimpleMove(direction.normalized * moveSpeed);
    }

    void LookAround()
    {
        if (Mouse.current == null || playerCamera == null)
            return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        transform.Rotate(Vector3.up * mouseDelta.x * mouseSensitivity);

        verticalRotation -= mouseDelta.y * mouseSensitivity;
        verticalRotation = Mathf.Clamp(verticalRotation, -80f, 80f);

        playerCamera.localRotation =
            Quaternion.Euler(verticalRotation, 0f, 0f);
    }
}