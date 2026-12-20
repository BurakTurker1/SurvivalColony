
using UnityEngine;
using UnityEngine.InputSystem;
public class MovementController : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;

    private SurvivorMovement selectedSurvivor;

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
    SelectSurvivor();

if (Mouse.current.rightButton.wasPressedThisFrame)
    MoveSelectedSurvivor();
    }

    private void SelectSurvivor()
    {
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            SurvivorMovement survivor =
                hit.collider.GetComponentInParent<SurvivorMovement>();

            if (survivor != null)
            {
                selectedSurvivor = survivor;
                Debug.Log("Survivor seçildi.");
            }
        }
    }

    private void MoveSelectedSurvivor()
    {
        if (selectedSurvivor == null)
            return;

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, 1000f, groundLayer))
        {
            selectedSurvivor.MoveTo(hit.point);
            Debug.Log("Hareket emri verildi.");
        }
    }
}
