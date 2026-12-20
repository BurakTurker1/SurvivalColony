
using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class SelectionIndicator : MonoBehaviour
{
    [SerializeField] private float radius = 0.75f;
    [SerializeField] private float lineWidth = 0.04f;
    [SerializeField] private int segments = 48;

    private LineRenderer lineRenderer;

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();

        lineRenderer.useWorldSpace = false;
        lineRenderer.loop = true;
        lineRenderer.positionCount = segments;

        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;

        lineRenderer.startColor = Color.cyan;
        lineRenderer.endColor = Color.cyan;

        Shader shader = Shader.Find("Universal Render Pipeline/Unlit");

        if (shader == null)
            shader = Shader.Find("Sprites/Default");

        lineRenderer.material = new Material(shader);

        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            lineRenderer.SetPosition(i, new Vector3(x, -0.95f, z));
        }

        lineRenderer.enabled = false;
    }

    public void SetSelected(bool selected)
    {
        lineRenderer.enabled = selected;
    }
}
