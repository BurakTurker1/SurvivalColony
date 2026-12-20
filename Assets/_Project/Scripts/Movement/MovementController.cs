
using UnityEngine.AI;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MovementController : MonoBehaviour
{
    [SerializeField] private SelectionBoxUI selectionBoxUI;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float dragThreshold = 10f;
    [SerializeField] private float formationSpacing = 1.5f;
    [SerializeField] private int maxFormationColumns = 3;
    [SerializeField] private float sampleDistance = 2f;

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

    if (!Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
        return;

    int count = selectedSurvivors.Count;

    int columns = Mathf.Min(count, maxFormationColumns);
    int rows = Mathf.CeilToInt((float)count / columns);

    // Grubun mevcut merkezini hesapla.
    Vector3 groupCenter = Vector3.zero;
    int validCount = 0;

    foreach (SurvivorMovement survivor in selectedSurvivors)
    {
        if (survivor == null)
            continue;

        groupCenter += survivor.transform.position;
        validCount++;
    }

    if (validCount == 0)
        return;

    groupCenter /= validCount;

    // Grubun hareket yönünü hesapla.
    Vector3 movementDirection = hit.point - groupCenter;
    movementDirection.y = 0f;

    if (movementDirection.sqrMagnitude < 0.01f)
        movementDirection = mainCamera.transform.forward;

    movementDirection.Normalize();

    // Formasyonun sağ yönünü hesapla.
    Vector3 rightDirection =
        Vector3.Cross(Vector3.up, movementDirection).normalized;

    // Formasyon hedeflerini oluştur.
    int index = 0;

    for (int row = 0; row < rows; row++)
    {
        for (int column = 0; column < columns; column++)
        {
            if (index >= count)
                break;

            SurvivorMovement survivor = selectedSurvivors[index];
            index++;

            if (survivor == null)
                continue;

            float offsetX =
                (column - (columns - 1) * 0.5f) * formationSpacing;

            float offsetZ =
                (row - (rows - 1) * 0.5f) * formationSpacing;

            Vector3 formationPosition =
                hit.point +
                rightDirection * offsetX -
                movementDirection * offsetZ;

            if (NavMesh.SamplePosition(
                formationPosition,
                out NavMeshHit navHit,
                sampleDistance,
                NavMesh.AllAreas))
            {
                survivor.MoveTo(navHit.position);
            }
            else
            {
                Debug.LogWarning(
                    survivor.name + " için uygun NavMesh hedefi bulunamadı."
                );
            }
        }
    }

    Debug.Log("Yönlü formasyon hareket emri verildi.");
}


}
