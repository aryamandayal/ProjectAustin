using UnityEngine;
using UnityEngine.InputSystem;

public class TinaPoopController : MonoBehaviour
{
    private enum PoopState
    {
        Waiting,
        PrePoopRitual,
        Pooping,
        ResultMessage
    }

    [Header("References")]
    [SerializeField] private TinaExcitement excitement;
    [SerializeField] private Transform poopSpawnPoint;

    [Header("Poop Settings")]
    [SerializeField] private bool needsToPoop = true;
    [SerializeField] private float triggerExcitementThreshold = 70f;
    [SerializeField] private float prePoopChancePerSecond = 0.3f;
    [SerializeField] private float prePoopRitualDuration = 3.5f;
    [SerializeField] private float falseAlarmChance = 0.4f;
    [SerializeField] private float poopAnimationDuration = 2.5f;
    [SerializeField] private float poopSpawnBackOffset = 0.6f;
    [SerializeField] private float resultMessageSeconds = 2f;
    [SerializeField] private LayerMask groundMask = ~0;

    [Header("Debug UI")]
    [SerializeField] private bool showDebugUi = true;
    [SerializeField] private float debugUiScale = 2f;

    [Header("Debug")]
    [SerializeField] private PoopState currentState = PoopState.Waiting;
    [SerializeField] private float stateTimer;
    [SerializeField] private string stateMessage = "Waiting";
    [SerializeField] private int poopsSpawned;
    [SerializeField] private int poopsPickedUp;
    [SerializeField] private float lastOutcomeRoll = -1f;

    public bool NeedsToPoop => needsToPoop;
    public int PoopsSpawned => poopsSpawned;
    public int PoopsPickedUp => poopsPickedUp;
    public bool IsMovementLocked => currentState == PoopState.PrePoopRitual || currentState == PoopState.Pooping;

    private void Awake()
    {
        if (excitement == null)
        {
            excitement = GetComponent<TinaExcitement>();
        }
    }

    private void Update()
    {
        ReadDebugInput();
        UpdatePoopState();
    }

    public void NotifyPoopPickedUp()
    {
        poopsPickedUp++;
    }

    private void ReadDebugInput()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (Keyboard.current.oKey.wasPressedThisFrame)
        {
            StartPrePoopRitual();
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetPoopDebugState();
        }
    }

    private void UpdatePoopState()
    {
        switch (currentState)
        {
            case PoopState.Waiting:
                TryStartNaturalPrePoop();
                break;
            case PoopState.PrePoopRitual:
                TickPrePoopRitual();
                break;
            case PoopState.Pooping:
                TickPooping();
                break;
            case PoopState.ResultMessage:
                TickResultMessage();
                break;
        }
    }

    private void TryStartNaturalPrePoop()
    {
        if (!needsToPoop || excitement == null || excitement.CurrentExcitement < triggerExcitementThreshold)
        {
            return;
        }

        if (Random.value <= prePoopChancePerSecond * Time.deltaTime)
        {
            StartPrePoopRitual();
        }
    }

    private void StartPrePoopRitual()
    {
        if (currentState == PoopState.PrePoopRitual || currentState == PoopState.Pooping)
        {
            return;
        }

        currentState = PoopState.PrePoopRitual;
        stateTimer = prePoopRitualDuration;
        stateMessage = "Pre-poop ritual";
    }

    private void TickPrePoopRitual()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer > 0f)
        {
            return;
        }

        lastOutcomeRoll = Random.value;

        if (lastOutcomeRoll <= falseAlarmChance)
        {
            currentState = PoopState.ResultMessage;
            stateTimer = resultMessageSeconds;
            stateMessage = "False alarm";
            return;
        }

        currentState = PoopState.Pooping;
        stateTimer = poopAnimationDuration;
        stateMessage = "Pooping";
    }

    private void TickPooping()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer > 0f)
        {
            return;
        }

        SpawnPoopPickup();
        needsToPoop = false;
        excitement?.ResetExcitement();

        currentState = PoopState.ResultMessage;
        stateTimer = resultMessageSeconds;
        stateMessage = "Poop spawned";
    }

    private void TickResultMessage()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            currentState = PoopState.Waiting;
            stateMessage = needsToPoop ? "Waiting" : "Done";
        }
    }

    private void ResetPoopDebugState()
    {
        needsToPoop = true;
        currentState = PoopState.Waiting;
        stateTimer = 0f;
        stateMessage = "Waiting";
        lastOutcomeRoll = -1f;
    }

    private void SpawnPoopPickup()
    {
        Vector3 spawnPosition = GetPoopSpawnPosition();
        GameObject poop = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        poop.name = "PoopPickup";
        poop.transform.position = spawnPosition;
        poop.transform.localScale = new Vector3(0.35f, 0.18f, 0.35f);

        Renderer poopRenderer = poop.GetComponent<Renderer>();

        if (poopRenderer != null)
        {
            poopRenderer.material.color = new Color(0.22f, 0.11f, 0.04f);
        }

        poop.AddComponent<PoopPickup>();
        poopsSpawned++;
    }

    private Vector3 GetPoopSpawnPosition()
    {
        Transform spawnTransform = poopSpawnPoint != null ? poopSpawnPoint : transform;
        Vector3 spawnPosition = spawnTransform.position - spawnTransform.forward * poopSpawnBackOffset;

        if (Physics.Raycast(spawnPosition + Vector3.up * 2f, Vector3.down, out RaycastHit hit, 6f, groundMask, QueryTriggerInteraction.Ignore))
        {
            spawnPosition.y = hit.point.y + 0.08f;
        }
        else
        {
            spawnPosition.y = Mathf.Max(0.08f, spawnPosition.y);
        }

        return spawnPosition;
    }

    private void OnGUI()
    {
        if (!showDebugUi)
        {
            return;
        }

        Matrix4x4 previousMatrix = GUI.matrix;
        GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(debugUiScale, debugUiScale, 1f));

        GUI.Label(new Rect(12f, 360f, 360f, 24f), $"Poop: {stateMessage}");
        GUI.Label(new Rect(12f, 386f, 360f, 24f), $"Needs Poop: {needsToPoop}  Spawned: {poopsSpawned}  Picked Up: {poopsPickedUp}");
        GUI.Label(new Rect(12f, 412f, 420f, 24f), $"Last Roll: {FormatLastRoll()}  False Alarm If <= {falseAlarmChance:F2}");
        GUI.Label(new Rect(12f, 438f, 460f, 24f), "Debug: O = force poop ritual, R = reset poop need, E = pick up nearby poop");

        GUI.matrix = previousMatrix;
    }

    private string FormatLastRoll()
    {
        return lastOutcomeRoll < 0f ? "none" : lastOutcomeRoll.ToString("F2");
    }
}
