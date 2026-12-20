
using UnityEngine;
using UnityEngine.InputSystem;

public class RTSCameraController : MonoBehaviour
{
    [SerializeField] private float zoomSpeed = 20f;
    [SerializeField] private float minZoom = 5f;
    [SerializeField] private float maxZoom = 20f;

    private Camera controlledCamera;

    private void Awake()
    {
        controlledCamera = GetComponent<Camera>();

        if (controlledCamera == null)
            controlledCamera = Camera.main;
    }

    private void Update()
    {
        if (Mouse.current == null || controlledCamera == null)
            return;

        float scroll = Mouse.current.scroll.ReadValue().y;

        if (Mathf.Abs(scroll) < 0.01f)
            return;

        float newSize = controlledCamera.orthographicSize -
                        scroll * zoomSpeed * 0.01f;

        controlledCamera.orthographicSize =
            Mathf.Clamp(newSize, minZoom, maxZoom);
    }
}
