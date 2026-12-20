
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    [SerializeField] private SelectionBoxUI selectionBoxUI;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float dragThreshold = 10f;

    private readonly List<SurvivorMovement> selectedSurvivors = new();

    private Vector2 dragStartPosition;
    private bool isDragging;

    private void Awake()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
            StartSelection();

        if (Mouse.current.leftButton.isPressed)
            UpdateSelection();

        if (Mouse.current.leftButton.wasReleasedThisFrame)
            FinishSelection();

        if (Mouse.current.rightButton.wasPressedThisFrame)
            MoveSelectedSurvivors();
    }

    private void StartSelection()
    {
        dragStartPosition = Mouse.current.position.ReadValue();
        if (selectionBoxUI != null)
        selectionBoxUI.StartBox(dragStartPosition);
        isDragging = false;
    }

    private void UpdateSelection()
    {
        Vector2 currentPosition = Mouse.current.position.ReadValue();

        if (Vector2.Distance(dragStartPosition, currentPosition) > dragThreshold)
            isDragging = true;
        if (selectionBoxUI != null)
            selectionBoxUI.UpdateBox(currentPosition);
    }

    private void FinishSelection()
    {
        Vector2 endPosition = Mouse.current.position.ReadValue();

        if (isDragging)
            SelectSurvivorsInArea(dragStartPosition, endPosition);
        else
            SelectSingleSurvivor(endPosition);

        isDragging = false;
        if (selectionBoxUI != null)
    selectionBoxUI.HideBox();
    }

    private void SelectSingleSurvivor(Vector2 mousePosition)
    {
        ClearSelection();

        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            SurvivorMovement survivor =
                hit.collider.GetComponentInParent<SurvivorMovement>();

            if (survivor != null)
                AddToSelection(survivor);
        }
    }

    private void SelectSurvivorsInArea(Vector2 start, Vector2 end)
    {
        ClearSelection();

        float minX = Mathf.Min(start.x, end.x);
        float maxX = Mathf.Max(start.x, end.x);
        float minY = Mathf.Min(start.y, end.y);
        float maxY = Mathf.Max(start.y, end.y);

        SurvivorMovement[] survivors =
            FindObjectsByType<SurvivorMovement>(FindObjectsSortMode.None);

        foreach (SurvivorMovement survivor in survivors)
        {
            Vector3 screenPosition =
                mainCamera.WorldToScreenPoint(survivor.transform.position);

            if (screenPosition.z < 0)
                continue;

            bool inside =
                screenPosition.x >= minX &&
                screenPosition.x <= maxX &&
                screenPosition.y >= minY &&
                screenPosition.y <= maxY;

            if (inside)
                AddToSelection(survivor);
        }

        Debug.Log("Seçilen karakter sayısı: " + selectedSurvivors.Count);
    }

    private void AddToSelection(SurvivorMovement survivor)
    {
        if (survivor == null || selectedSurvivors.Contains(survivor))
            return;

        selectedSurvivors.Add(survivor);

        SelectionIndicator indicator =
            survivor.GetComponent<SelectionIndicator>();

        if (indicator != null)
            indicator.SetSelected(true);
    }

    private void ClearSelection()
    {
        foreach (SurvivorMovement survivor in selectedSurvivors)
        {
            if (survivor == null)
                continue;

            SelectionIndicator indicator =
                survivor.GetComponent<SelectionIndicator>();

            if (indicator != null)
                indicator.SetSelected(false);
        }

        selectedSurvivors.Clear();
    }

    private void MoveSelectedSurvivors()
    {
        if (selectedSurvivors.Count == 0)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Ray ray = mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
        {
            foreach (SurvivorMovement survivor in selectedSurvivors)
            {
                if (survivor != null)
                    survivor.MoveTo(hit.point);
            }

            Debug.Log("Hareket emri verildi. Karakter sayısı: " +
                      selectedSurvivors.Count);
        }
    }
}
