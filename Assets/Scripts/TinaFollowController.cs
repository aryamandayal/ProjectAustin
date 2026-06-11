using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class TinaFollowController : MonoBehaviour
{
    public enum TinaMovementState
    {
        Idle,
        Following,
        LeashTense
    }

    public enum PullIntensity
    {
        Light,
        Medium,
        Heavy,
        Spike
    }

    [Header("References")]
    [SerializeField] private Transform followTarget;
    [SerializeField] private TinaExcitement excitement;
    [SerializeField] private TinaPoopController poopController;

    [Header("Follow Settings")]
    [SerializeField] private float followDistance = 2f;
    [SerializeField] private float maxLeashDistance = 4f;
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float catchUpSpeed = 6f;
    [SerializeField] private float turnSpeed = 12f;

    [Header("Pull Settings")]
    [SerializeField] private float mashThreshold = 100f;
    [SerializeField] private float mashGainPerPress = 12f;
    [SerializeField] private float defaultPullTimer = 6f;
    [SerializeField] private float randomPullTimerBonus = 3f;
    [SerializeField] private float pullTargetReachDistance = 0.4f;
    [SerializeField] private float successExcitementReduction = 20f;
    [SerializeField] private float failureExcitementBonus = 15f;
    [SerializeField] private float pullResultMessageSeconds = 1.5f;
    [SerializeField] private float playerDragDeadZone = 0.75f;
    [SerializeField] private float minimumPlayerDragTension = 0.35f;
    [SerializeField] private int leashBreakFailureThreshold = 3;
    [SerializeField] private bool showPullDebugUi = true;
    [SerializeField] private float debugUiScale = 2f;

    [Header("Debug")]
    [SerializeField] private TinaMovementState currentState;
    [SerializeField] private float currentLeashDistance;
    [SerializeField] private bool isPullActive;
    [SerializeField] private PullIntensity activePullIntensity;
    [SerializeField] private float pullMashProgress;
    [SerializeField] private float pullTimerRemaining;
    [SerializeField] private int consecutivePullFailures;
    [SerializeField] private string lastPullResultMessage;
    [SerializeField] private float pullResultMessageTimer;
    [SerializeField] private bool walkFailed;

    private Rigidbody rb;
    private Vector3 activePullTarget;
    private Vector3 activePullDirection;

    public TinaMovementState CurrentState => currentState;
    public float CurrentLeashDistance => currentLeashDistance;
    public bool IsLeashTense => currentState == TinaMovementState.LeashTense;
    public bool IsPullActive => isPullActive;
    public int ConsecutivePullFailures => consecutivePullFailures;
    public Vector3 ActivePullDirection => GetActivePlayerPullDirection();
    public float ActivePlayerDragMultiplier => GetActivePlayerDragMultiplier();
    public bool WalkFailed => walkFailed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Tina moves through physics, but this script controls her facing direction.
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        if (excitement == null)
        {
            excitement = GetComponent<TinaExcitement>();
        }

        if (poopController == null)
        {
            poopController = GetComponent<TinaPoopController>();
        }
    }

    private void Update()
    {
        UpdateActivePull();
        UpdatePullResultMessage();
    }

    private void FixedUpdate()
    {
        if (followTarget == null)
        {
            StopMoving();
            return;
        }

        if (walkFailed)
        {
            StopMoving();
            return;
        }

        if (poopController != null && poopController.IsMovementLocked)
        {
            isPullActive = false;
            activePullDirection = Vector3.zero;
            StopMoving();
            return;
        }

        if (isPullActive)
        {
            UpdateCurrentLeashDistance();
            MoveTowardPullTarget();
            return;
        }

        Vector3 flatToTarget = UpdateCurrentLeashDistance();

        if (currentLeashDistance <= followDistance)
        {
            currentState = TinaMovementState.Idle;
            StopMoving();
            return;
        }

        currentState = currentLeashDistance >= maxLeashDistance
            ? TinaMovementState.LeashTense
            : TinaMovementState.Following;

        float speed = currentState == TinaMovementState.LeashTense ? catchUpSpeed : moveSpeed;
        Vector3 moveDirection = flatToTarget.normalized;
        Vector3 currentVelocity = rb.linearVelocity;

        rb.linearVelocity = new Vector3(
            moveDirection.x * speed,
            currentVelocity.y,
            moveDirection.z * speed
        );

        FaceMoveDirection(moveDirection);
    }

    public bool TryStartPull(Vector3 pullTarget, PullIntensity intensity)
    {
        if (isPullActive || walkFailed)
        {
            return false;
        }

        isPullActive = true;
        activePullTarget = pullTarget;
        activePullIntensity = intensity;
        pullMashProgress = 0f;
        pullTimerRemaining = defaultPullTimer + Random.Range(0f, randomPullTimerBonus);
        lastPullResultMessage = string.Empty;
        pullResultMessageTimer = 0f;

        return true;
    }

    private void UpdateActivePull()
    {
        if (!isPullActive)
        {
            return;
        }

        pullTimerRemaining -= Time.deltaTime;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            pullMashProgress += mashGainPerPress;
        }

        if (pullMashProgress >= mashThreshold)
        {
            ResolvePullSuccess();
            return;
        }

        if (pullTimerRemaining <= 0f)
        {
            ResolvePullFailure();
        }
    }

    private void MoveTowardPullTarget()
    {
        Vector3 toPullTarget = activePullTarget - transform.position;
        Vector3 flatToPullTarget = Vector3.ProjectOnPlane(toPullTarget, Vector3.up);

        if (flatToPullTarget.magnitude <= pullTargetReachDistance)
        {
            activePullDirection = Vector3.zero;
            StopMoving();
            return;
        }

        Vector3 moveDirection = flatToPullTarget.normalized;
        activePullDirection = moveDirection;
        float speed = GetPullSpeed(activePullIntensity);
        Vector3 currentVelocity = rb.linearVelocity;

        rb.linearVelocity = new Vector3(
            moveDirection.x * speed,
            currentVelocity.y,
            moveDirection.z * speed
        );

        FaceMoveDirection(moveDirection);
    }

    private float GetPullSpeed(PullIntensity intensity)
    {
        switch (intensity)
        {
            case PullIntensity.Light:
                return moveSpeed * 0.8f;
            case PullIntensity.Medium:
                return moveSpeed * 1.1f;
            case PullIntensity.Heavy:
                return moveSpeed * 1.4f;
            case PullIntensity.Spike:
                return moveSpeed * 1.8f;
            default:
                return moveSpeed;
        }
    }

    private float GetPlayerDragMultiplier(PullIntensity intensity)
    {
        switch (intensity)
        {
            case PullIntensity.Light:
                return 0.4f;
            case PullIntensity.Medium:
                return 0.6f;
            case PullIntensity.Heavy:
                return 0.8f;
            case PullIntensity.Spike:
                return 1f;
            default:
                return 0.5f;
        }
    }

    private float GetActivePlayerDragMultiplier()
    {
        if (!isPullActive || followTarget == null || currentLeashDistance <= playerDragDeadZone)
        {
            return 0f;
        }

        float leashTension = Mathf.InverseLerp(playerDragDeadZone, maxLeashDistance, currentLeashDistance);
        leashTension = Mathf.Max(minimumPlayerDragTension, leashTension);

        return GetPlayerDragMultiplier(activePullIntensity) * leashTension;
    }

    private Vector3 GetActivePlayerPullDirection()
    {
        if (!isPullActive || followTarget == null)
        {
            return Vector3.zero;
        }

        Vector3 fromPlayerToTina = transform.position - followTarget.position;
        Vector3 flatFromPlayerToTina = Vector3.ProjectOnPlane(fromPlayerToTina, Vector3.up);

        if (flatFromPlayerToTina.sqrMagnitude <= 0.001f)
        {
            return Vector3.zero;
        }

        return flatFromPlayerToTina.normalized;
    }

    private Vector3 UpdateCurrentLeashDistance()
    {
        Vector3 toTarget = followTarget.position - transform.position;
        Vector3 flatToTarget = Vector3.ProjectOnPlane(toTarget, Vector3.up);
        currentLeashDistance = flatToTarget.magnitude;
        return flatToTarget;
    }

    private void ResolvePullSuccess()
    {
        isPullActive = false;
        pullMashProgress = mashThreshold;
        consecutivePullFailures = 0;
        lastPullResultMessage = "You stopped Tina!";
        pullResultMessageTimer = pullResultMessageSeconds;
        activePullDirection = Vector3.zero;
        excitement?.ReduceExcitement(successExcitementReduction);
        StopMoving();
    }

    private void ResolvePullFailure()
    {
        isPullActive = false;
        pullMashProgress = 0f;
        consecutivePullFailures++;
        lastPullResultMessage = GetFailureMessage();
        pullResultMessageTimer = pullResultMessageSeconds;
        activePullDirection = Vector3.zero;
        excitement?.AddExcitement(failureExcitementBonus);
        StopMoving();

        if (consecutivePullFailures >= leashBreakFailureThreshold)
        {
            TriggerLeashBreakFailure();
        }
    }

    private string GetFailureMessage()
    {
        if (consecutivePullFailures >= leashBreakFailureThreshold)
        {
            return "Leash broke - walk failed!";
        }

        if (consecutivePullFailures == leashBreakFailureThreshold - 1)
        {
            return "Leash critical!";
        }

        if (consecutivePullFailures > 0)
        {
            return "Leash strain!";
        }

        return "Tina won the pull!";
    }

    private void TriggerLeashBreakFailure()
    {
        walkFailed = true;
        isPullActive = false;
        pullTimerRemaining = 0f;
        pullMashProgress = 0f;
        lastPullResultMessage = "Leash broke - walk failed!";
        pullResultMessageTimer = Mathf.Infinity;
        activePullDirection = Vector3.zero;
        StopMoving();
    }

    private void UpdatePullResultMessage()
    {
        if (walkFailed)
        {
            return;
        }

        if (pullResultMessageTimer <= 0f)
        {
            return;
        }

        pullResultMessageTimer -= Time.deltaTime;

        if (pullResultMessageTimer <= 0f)
        {
            lastPullResultMessage = string.Empty;
        }
    }

    private void StopMoving()
    {
        Vector3 currentVelocity = rb.linearVelocity;
        rb.linearVelocity = new Vector3(0f, currentVelocity.y, 0f);
    }

    private void FaceMoveDirection(Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude <= 0.001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
        rb.MoveRotation(Quaternion.Slerp(rb.rotation, targetRotation, turnSpeed * Time.fixedDeltaTime));
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, followDistance);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, maxLeashDistance);
    }

    private void OnGUI()
    {
        if (!showPullDebugUi || (!isPullActive && pullResultMessageTimer <= 0f && !walkFailed))
        {
            return;
        }

        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(debugUiScale, debugUiScale, 1f));

        if (!isPullActive)
        {
            GUI.Label(new Rect(12f, 204f, 320f, 24f), lastPullResultMessage);
            GUI.Label(new Rect(12f, 230f, 320f, 24f), $"Pull Failures: {consecutivePullFailures}");
            GUI.Label(new Rect(12f, 256f, 320f, 24f), $"Leash Break At: {leashBreakFailureThreshold}");

            if (walkFailed)
            {
                GUI.Label(new Rect(12f, 282f, 320f, 24f), "Prototype fail state: stop Play Mode to restart");
            }

            GUI.matrix = previousMatrix;
            return;
        }

        float normalizedMash = mashThreshold > 0f ? pullMashProgress / mashThreshold : 0f;
        Rect backgroundRect = new Rect(12f, 204f, 260f, 30f);
        Rect fillRect = new Rect(12f, 204f, 260f * Mathf.Clamp01(normalizedMash), 30f);

        GUI.Box(backgroundRect, string.Empty);
        GUI.Box(fillRect, string.Empty);
        GUI.Label(new Rect(20f, 210f, 250f, 24f), $"Counter Pull: {Mathf.CeilToInt(pullMashProgress)} / {Mathf.CeilToInt(mashThreshold)}");
        GUI.Label(new Rect(12f, 240f, 320f, 24f), $"Pull: {activePullIntensity}  Time: {pullTimerRemaining:F1}s");
        GUI.Label(new Rect(12f, 266f, 320f, 24f), "Mash Space to stop Tina");
        GUI.Label(new Rect(12f, 292f, 320f, 24f), $"Pull Failures: {consecutivePullFailures}");
        GUI.Label(new Rect(12f, 318f, 320f, 24f), $"Leash Break At: {leashBreakFailureThreshold}");

        GUI.matrix = previousMatrix;
    }
}
