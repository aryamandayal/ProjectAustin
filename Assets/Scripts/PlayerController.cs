using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private TinaFollowController tinaFollowController;
    [SerializeField] private TinaPoopController tinaPoopController;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float sprintSpeed = 9f;
    [SerializeField] private float jumpForce = 5f;
    [SerializeField] private float playerControlDuringPull = 0.45f;

    [Header("Stamina")]
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float exhaustedMoveSpeed = 3f;
    [SerializeField] private float sprintDrainPerSecond = 22f;
    [SerializeField] private float walkingRecoveryPerSecond = 13f;
    [SerializeField] private float standingRecoveryPerSecond = 20f;
    [SerializeField] private float sprintLockoutThreshold = 5f;
    [SerializeField] private float exhaustedRecoveryDelay = 2f;
    [SerializeField] private bool showDebugStaminaUi = true;
    [SerializeField] private float debugUiScale = 2f;

    [Header("Mouse Look")]
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    [Header("Ground Check")]
    [SerializeField] private LayerMask groundMask = ~0;
    [SerializeField] private float groundCheckDistance = 0.08f;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private float jumpCooldown = 0.2f;
    [SerializeField] private float groundedVerticalVelocityTolerance = 0.1f;

    [Header("Interaction")]
    [SerializeField] private float poopPickupDistance = 2f;
    [SerializeField] private LayerMask poopPickupMask = ~0;

    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;
    private Vector2 moveInput;
    private float yaw;
    private float pitch;
    private bool jumpQueued;
    private float currentStamina;
    private float currentHorizontalSpeed;
    private bool wantsToSprint;
    private bool isSprinting;
    private bool isExhausted;
    private float exhaustedRecoveryTimer;
    private float lastJumpTime = -999f;
    private readonly Collider[] groundCheckHits = new Collider[8];
    private readonly Collider[] poopPickupHits = new Collider[8];

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();

        // The Rigidbody handles physics movement. Rotation is controlled by this script.
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (groundCheckDistance > 0.3f)
        {
            groundCheckDistance = 0.08f;
        }

        if (playerCamera == null)
        {
            playerCamera = GetComponentInChildren<Camera>();
        }

        if (tinaFollowController == null)
        {
            tinaFollowController = FindAnyObjectByType<TinaFollowController>();
        }

        if (tinaPoopController == null)
        {
            tinaPoopController = FindAnyObjectByType<TinaPoopController>();
        }

        currentStamina = maxStamina;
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
        if (IsWalkFailed())
        {
            moveInput = Vector2.zero;
            wantsToSprint = false;
            isSprinting = false;
            jumpQueued = false;
            UpdateMouseLook();
            return;
        }

        ReadMoveInput();
        ReadSprintInput();
        ReadJumpInput();
        ReadInteractionInput();
        UpdateStamina();
        UpdateMouseLook();
    }

    private void FixedUpdate()
    {
        if (IsWalkFailed())
        {
            StopHorizontalMovement();
            return;
        }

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
        if (tinaFollowController != null && tinaFollowController.IsPullActive)
        {
            return;
        }

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            jumpQueued = true;
        }
    }

    private void ReadSprintInput()
    {
        wantsToSprint = Keyboard.current != null
            && (Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed);
    }

    private void ReadInteractionInput()
    {
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryPickupNearbyPoop();
        }
    }

    private void UpdateStamina()
    {
        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        bool canStartSprint = !isExhausted && currentStamina >= sprintLockoutThreshold;
        bool canContinueSprint = isSprinting && currentStamina > 0f;

        // The lockout threshold only prevents starting a new sprint.
        // Once sprinting has started, stamina can drain all the way to zero.
        isSprinting = wantsToSprint && isMoving && (canStartSprint || canContinueSprint);

        if (isSprinting)
        {
            currentStamina -= sprintDrainPerSecond * Time.deltaTime;

            if (currentStamina <= 0f)
            {
                currentStamina = 0f;
                isExhausted = true;
                exhaustedRecoveryTimer = exhaustedRecoveryDelay;
                isSprinting = false;
            }

            return;
        }

        if (isExhausted && exhaustedRecoveryTimer > 0f)
        {
            exhaustedRecoveryTimer -= Time.deltaTime;
            return;
        }

        float recoveryRate = isMoving ? walkingRecoveryPerSecond : standingRecoveryPerSecond;
        currentStamina = Mathf.Min(currentStamina + recoveryRate * Time.deltaTime, maxStamina);

        if (isExhausted && currentStamina >= sprintLockoutThreshold)
        {
            isExhausted = false;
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
        float currentMoveSpeed = isExhausted ? exhaustedMoveSpeed : moveSpeed;

        if (isSprinting)
        {
            currentMoveSpeed = sprintSpeed;
        }

        Vector3 targetHorizontalVelocity = (forward * moveInput.y + right * moveInput.x) * currentMoveSpeed;

        if (tinaFollowController != null && tinaFollowController.IsPullActive)
        {
            float pullDrag = Mathf.Clamp01(tinaFollowController.ActivePlayerDragMultiplier);
            Vector3 pullVelocity = tinaFollowController.ActivePullDirection * currentMoveSpeed * pullDrag;
            targetHorizontalVelocity = targetHorizontalVelocity * playerControlDuringPull + pullVelocity;
        }

        Vector3 currentVelocity = rb.linearVelocity;

        rb.linearVelocity = new Vector3(targetHorizontalVelocity.x, currentVelocity.y, targetHorizontalVelocity.z);
        currentHorizontalSpeed = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;
    }

    private void TryJump()
    {
        if (!jumpQueued)
        {
            return;
        }

        jumpQueued = false;

        if (!CanJump())
        {
            return;
        }

        Vector3 currentVelocity = rb.linearVelocity;
        rb.linearVelocity = new Vector3(currentVelocity.x, 0f, currentVelocity.z);
        rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        lastJumpTime = Time.time;
    }

    private bool CanJump()
    {
        if (Time.time < lastJumpTime + jumpCooldown)
        {
            return false;
        }

        if (rb.linearVelocity.y > groundedVerticalVelocityTolerance)
        {
            return false;
        }

        return IsGrounded();
    }

    private bool IsWalkFailed()
    {
        return tinaFollowController != null && tinaFollowController.WalkFailed;
    }

    private void StopHorizontalMovement()
    {
        Vector3 currentVelocity = rb.linearVelocity;
        rb.linearVelocity = new Vector3(0f, currentVelocity.y, 0f);
        currentHorizontalSpeed = 0f;
    }

    private void TryPickupNearbyPoop()
    {
        int hitCount = Physics.OverlapSphereNonAlloc(
            transform.position,
            poopPickupDistance,
            poopPickupHits,
            poopPickupMask,
            QueryTriggerInteraction.Collide
        );

        PoopPickup closestPickup = null;
        float closestDistanceSqr = float.MaxValue;

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = poopPickupHits[i];

            if (hit == null)
            {
                continue;
            }

            PoopPickup pickup = hit.GetComponentInParent<PoopPickup>();

            if (pickup == null || pickup.IsPickedUp)
            {
                continue;
            }

            float distanceSqr = (pickup.transform.position - transform.position).sqrMagnitude;

            if (distanceSqr < closestDistanceSqr)
            {
                closestPickup = pickup;
                closestDistanceSqr = distanceSqr;
            }
        }

        if (closestPickup != null && closestPickup.TryPickUp())
        {
            tinaPoopController?.NotifyPoopPickedUp();
        }
    }

    private bool IsGrounded()
    {
        Vector3 checkPosition = GetGroundCheckPosition();
        int hitCount = Physics.OverlapSphereNonAlloc(
            checkPosition,
            groundCheckRadius,
            groundCheckHits,
            groundMask,
            QueryTriggerInteraction.Ignore
        );

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = groundCheckHits[i];

            if (hit == null || hit.attachedRigidbody == rb)
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private Vector3 GetGroundCheckPosition()
    {
        Vector3 worldCenter = transform.TransformPoint(capsuleCollider.center);
        float scaledHeight = capsuleCollider.height * Mathf.Abs(transform.lossyScale.y);
        float groundProbeOffset = Mathf.Max(0f, scaledHeight * 0.5f - groundCheckRadius + groundCheckDistance);

        return worldCenter + Vector3.down * groundProbeOffset;
    }

    private void OnGUI()
    {
        if (!showDebugStaminaUi)
        {
            return;
        }

        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(debugUiScale, debugUiScale, 1f));

        float normalizedStamina = maxStamina > 0f ? currentStamina / maxStamina : 0f;
        Rect backgroundRect = new Rect(12f, 12f, 260f, 30f);
        Rect fillRect = new Rect(12f, 12f, 260f * normalizedStamina, 30f);

        GUI.Box(backgroundRect, string.Empty);
        GUI.Box(fillRect, string.Empty);
        string status = isExhausted ? " Exhausted" : string.Empty;
        GUI.Label(new Rect(20f, 18f, 250f, 24f), $"Stamina: {Mathf.CeilToInt(currentStamina)}{status}");
        GUI.Label(new Rect(12f, 48f, 320f, 24f), $"Speed: {currentHorizontalSpeed:F1} units/sec");
        GUI.Label(new Rect(12f, 74f, 320f, 24f), $"State: {GetMovementStateLabel()}");

        if (isExhausted && exhaustedRecoveryTimer > 0f)
        {
            GUI.Label(new Rect(12f, 100f, 320f, 24f), $"Recovery delay: {exhaustedRecoveryTimer:F1}s");
        }

        GUI.matrix = previousMatrix;
    }

    private string GetMovementStateLabel()
    {
        if (isExhausted)
        {
            return "Exhausted";
        }

        if (isSprinting)
        {
            return "Sprinting";
        }

        if (moveInput.sqrMagnitude > 0.01f)
        {
            return "Walking";
        }

        return "Idle";
    }
}
