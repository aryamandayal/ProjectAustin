using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TinaPullTrigger : MonoBehaviour
{
    [Header("Pull")]
    [SerializeField] private TinaFollowController.PullIntensity intensity = TinaFollowController.PullIntensity.Medium;
    [SerializeField] private Transform pullTarget;
    [SerializeField] private float excitementBonus = 10f;
    [SerializeField] private bool triggerOnce = false;
    [SerializeField] private float retriggerDelay = 1f;

    private bool hasTriggered;
    private float nextAllowedTriggerTime;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryTriggerPull(other);
    }

    private void OnTriggerStay(Collider other)
    {
        TryTriggerPull(other);
    }

    private void TryTriggerPull(Collider other)
    {
        if (triggerOnce && hasTriggered)
        {
            return;
        }

        if (!triggerOnce && Time.time < nextAllowedTriggerTime)
        {
            return;
        }

        TinaFollowController tina = other.GetComponentInParent<TinaFollowController>();

        if (tina == null)
        {
            return;
        }

        Vector3 targetPosition = pullTarget != null ? pullTarget.position : transform.position;

        if (tina.TryStartPull(targetPosition, intensity))
        {
            hasTriggered = true;
            nextAllowedTriggerTime = Time.time + retriggerDelay;

            TinaExcitement excitement = tina.GetComponent<TinaExcitement>();
            excitement?.AddExcitement(excitementBonus);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 0.5f);

        if (pullTarget == null)
        {
            return;
        }

        Gizmos.DrawLine(transform.position, pullTarget.position);
        Gizmos.DrawWireSphere(pullTarget.position, 0.35f);
    }
}
