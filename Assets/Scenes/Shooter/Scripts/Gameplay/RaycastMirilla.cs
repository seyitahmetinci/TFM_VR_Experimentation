using UnityEngine;

public class RaycastMirilla : MonoBehaviour
{
    private const float Range = 20f;

    [Tooltip("Thickness of the ray, in metres.")]
    [SerializeField] private float width = 0.02f;
    [SerializeField] private LineRenderer lineRenderer;
    private void Start()
    {
        lineRenderer.startWidth = width;
        lineRenderer.endWidth = width;
        lineRenderer.positionCount = 2;
    }
    private void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, Range))
        {
            Color color = hit.transform.TryGetComponent(out IShootable _) ? Color.magenta : Color.yellow;
            DrawLine(hit.point, color);
        }
        else
        {
            DrawLine(transform.position + transform.forward * Range, Color.green);
        }
    }

    private void DrawLine(Vector3 end, Color color)
    {
        Debug.DrawLine(transform.position, end, color);
        lineRenderer.material.color = color;
        lineRenderer.SetPosition(0, transform.position);
        lineRenderer.SetPosition(1, end);
    }

}
