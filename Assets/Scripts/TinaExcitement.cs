using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TinaExcitement : MonoBehaviour
{
    public enum ExcitementState
    {
        Calm,
        Alert,
        Restless,
        HighlyStimulated
    }

    [Header("References")]
    [SerializeField] private TinaFollowController followController;

    [Header("Excitement")]
    [SerializeField] private float maxExcitement = 100f;
    [SerializeField] private float passiveAccumulationPerSecond = 1.2f;
    [SerializeField] private float movingSpeedThreshold = 0.1f;

    [Header("Debug UI")]
    [SerializeField] private bool showDebugUi = true;
    [SerializeField] private float debugUiScale = 2f;

    [Header("Debug")]
    [SerializeField] private float currentExcitement;
    [SerializeField] private ExcitementState currentState;

    private Rigidbody rb;

    public float CurrentExcitement => currentExcitement;
    public ExcitementState CurrentState => currentState;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (followController == null)
        {
            followController = GetComponent<TinaFollowController>();
        }

        UpdateExcitementState();
    }

    private void Update()
    {
        if (IsTinaWalking())
        {
            AddExcitement(passiveAccumulationPerSecond * Time.deltaTime);
        }

        UpdateExcitementState();
    }

    public void AddExcitement(float amount)
    {
        currentExcitement = Mathf.Clamp(currentExcitement + amount, 0f, maxExcitement);
    }

    public void ReduceExcitement(float amount)
    {
        currentExcitement = Mathf.Clamp(currentExcitement - amount, 0f, maxExcitement);
    }

    public void ResetExcitement()
    {
        currentExcitement = 0f;
    }

    private bool IsTinaWalking()
    {
        if (followController != null && followController.CurrentState != TinaFollowController.TinaMovementState.Idle)
        {
            return true;
        }

        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        return horizontalVelocity.magnitude > movingSpeedThreshold;
    }

    private void UpdateExcitementState()
    {
        if (currentExcitement < 30f)
        {
            currentState = ExcitementState.Calm;
            return;
        }

        if (currentExcitement < 60f)
        {
            currentState = ExcitementState.Alert;
            return;
        }

        if (currentExcitement < 80f)
        {
            currentState = ExcitementState.Restless;
            return;
        }

        currentState = ExcitementState.HighlyStimulated;
    }

    private void OnGUI()
    {
        if (!showDebugUi)
        {
            return;
        }

        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(debugUiScale, debugUiScale, 1f));

        float normalizedExcitement = maxExcitement > 0f ? currentExcitement / maxExcitement : 0f;
        Rect backgroundRect = new Rect(12f, 128f, 260f, 30f);
        Rect fillRect = new Rect(12f, 128f, 260f * normalizedExcitement, 30f);

        GUI.Box(backgroundRect, string.Empty);
        GUI.Box(fillRect, string.Empty);
        GUI.Label(new Rect(20f, 134f, 250f, 24f), $"Tina Excitement: {Mathf.CeilToInt(currentExcitement)}");
        GUI.Label(new Rect(12f, 164f, 320f, 24f), $"Tina State: {FormatStateLabel(currentState)}");

        GUI.matrix = previousMatrix;
    }

    private string FormatStateLabel(ExcitementState state)
    {
        if (state == ExcitementState.HighlyStimulated)
        {
            return "Highly Stimulated";
        }

        return state.ToString();
    }
}
