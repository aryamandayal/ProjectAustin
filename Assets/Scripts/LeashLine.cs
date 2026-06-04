using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class LeashLine : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform startPoint;
    [SerializeField] private Transform endPoint;

    [Header("Visuals")]
    [SerializeField] private float leashWidth = 0.04f;
    [SerializeField] private float slackDrop = 0.25f;
    [SerializeField] private Color leashColor = new Color(0.08f, 0.05f, 0.03f);

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        // Three points gives the leash a small sag instead of a perfectly straight laser line.
        lineRenderer.positionCount = 3;
        lineRenderer.useWorldSpace = true;
        lineRenderer.startWidth = leashWidth;
        lineRenderer.endWidth = leashWidth;
        lineRenderer.startColor = leashColor;
        lineRenderer.endColor = leashColor;

        if (lineRenderer.sharedMaterial == null)
        {
            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        }
    }

    private void LateUpdate()
    {
        if (startPoint == null || endPoint == null)
        {
            lineRenderer.enabled = false;
            return;
        }

        lineRenderer.enabled = true;

        Vector3 start = startPoint.position;
        Vector3 end = endPoint.position;
        Vector3 middle = (start + end) * 0.5f + Vector3.down * slackDrop;

        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, middle);
        lineRenderer.SetPosition(2, end);
    }
}
