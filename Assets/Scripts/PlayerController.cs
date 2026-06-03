using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 5f;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float groundCheckDistance = 1.05f;
    [SerializeField] private float groundCheckRadius = 0.2f;

    private Rigidbody rb;
    private Vector2 moveInput;
    private float yaw;
    private float pitch;
    private bool jumpQueued;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // The Rigidbody handles physics movement. Rotation is controlled by this script.
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        yaw = transform.eulerAngles.y;
    }

    private void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        ReadMoveInput();
        ReadJumpInput();
        UpdateMouseLook();
    }

    private void FixedUpdate()
    {
        MoveWithRigidbody();
        TryJump();
    }

    private void ReadMoveInput()
    {
        moveInput = Vector2.zero;

        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.wKey.isPressed)
        {
            moveInput.y += 1f;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            moveInput.y -= 1f;
        }

        if (Keyboard.current.dKey.isPressed)
        {
            moveInput.x += 1f;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            moveInput.x -= 1f;
        }

        // Prevent diagonal movement from being faster than forward movement.
        moveInput = Vector2.ClampMagnitude(moveInput, 1f);
    }

    private void ReadJumpInput()
    {
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpQueued = true;
        }
    }

    private void UpdateMouseLook()
    {
        if (Mouse.current == null || playerCamera == null)
        {
            return;
        }

        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity;

        yaw += mouseDelta.x;
        pitch = Mathf.Clamp(pitch - mouseDelta.y, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void MoveWithRigidbody()
    {
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized;
        Vector3 targetHorizontalVelocity = (forward * moveInput.y + right * moveInput.x) * moveSpeed;
        Vector3 currentVelocity = rb.linearVelocity;

        rb.linearVelocity = new Vector3(targetHorizontalVelocity.x, currentVelocity.y, targetHorizontalVelocity.z);
    }

    private void TryJump()
    {
        if (!jumpQueued)
        {
            return;
        }

        jumpQueued = false;

        if (!IsGrounded())
        {
            return;
        }

        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
    }

    private bool IsGrounded()
    {
        Vector3 checkPosition = transform.position + Vector3.down * groundCheckDistance;
        return Physics.CheckSphere(checkPosition, groundCheckRadius, groundMask, QueryTriggerInteraction.Ignore);
    }
}
