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

    private Rigidbody rb;
    private Vector3 activePullTarget;

    public TinaMovementState CurrentState => currentState;
    public float CurrentLeashDistance => currentLeashDistance;
    public bool IsLeashTense => currentState == TinaMovementState.LeashTense;
    public bool IsPullActive => isPullActive;
    public int ConsecutivePullFailures => consecutivePullFailures;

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
    }

    private void Update()
    {
        UpdateActivePull();
    }

    private void FixedUpdate()
    {
        if (followTarget == null)
        {
            StopMoving();
            return;
        }

        if (isPullActive)
        {
            MoveTowardPullTarget();
            return;
        }

        Vector3 toTarget = followTarget.position - transform.position;
        Vector3 flatToTarget = Vector3.ProjectOnPlane(toTarget, Vector3.up);
        currentLeashDistance = flatToTarget.magnitude;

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
        if (isPullActive)
        {
            return false;
        }

        isPullActive = true;
        activePullTarget = pullTarget;
        activePullIntensity = intensity;
        pullMashProgress = 0f;
        pullTimerRemaining = defaultPullTimer + Random.Range(0f, randomPullTimerBonus);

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
            StopMoving();
            return;
        }

        Vector3 moveDirection = flatToPullTarget.normalized;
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

    private void ResolvePullSuccess()
    {
        isPullActive = false;
        pullMashProgress = mashThreshold;
        consecutivePullFailures = 0;
        excitement?.ReduceExcitement(successExcitementReduction);
        StopMoving();
    }

    private void ResolvePullFailure()
    {
        isPullActive = false;
        pullMashProgress = 0f;
        consecutivePullFailures++;
        StopMoving();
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
        if (!showPullDebugUi || !isPullActive)
        {
            return;
        }

        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(debugUiScale, debugUiScale, 1f));

        float normalizedMash = mashThreshold > 0f ? pullMashProgress / mashThreshold : 0f;
        Rect backgroundRect = new Rect(12f, 204f, 260f, 30f);
        Rect fillRect = new Rect(12f, 204f, 260f * Mathf.Clamp01(normalizedMash), 30f);

        GUI.Box(backgroundRect, string.Empty);
        GUI.Box(fillRect, string.Empty);
        GUI.Label(new Rect(20f, 210f, 250f, 24f), $"Counter Pull: {Mathf.CeilToInt(pullMashProgress)} / {Mathf.CeilToInt(mashThreshold)}");
        GUI.Label(new Rect(12f, 240f, 320f, 24f), $"Pull: {activePullIntensity}  Time: {pullTimerRemaining:F1}s");
        GUI.Label(new Rect(12f, 266f, 320f, 24f), "Mash Space to stop Tina");

        GUI.matrix = previousMatrix;
    }
}
