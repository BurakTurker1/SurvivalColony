
using UnityEngine;
using UnityEngine.InputSystem;

public class TaskSystemTest : MonoBehaviour
{
    [SerializeField] private SurvivorTaskController targetController;
    [SerializeField] private Transform targetPoint;
    [SerializeField] private SurvivorInventory targetInventory;
    [SerializeField] private SurvivorInventory secondInventory;
    [SerializeField] private ResourceStorage targetStorage;

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            SurvivorTask gatherTask = new SurvivorTask(
                TaskType.GatherResource,
                targetPoint.position,
                targetPoint.gameObject,
                5,
                "Wood"
            );

            SurvivorTask deliverTask = new SurvivorTask(
                TaskType.DeliverResource,
                targetStorage.transform.position,
                targetStorage.gameObject,
                5,
                "Wood"
            );

            targetController.AddTask(gatherTask);
            targetController.AddTask(deliverTask);
        }

        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            targetInventory.PrintInventory();
            secondInventory.PrintInventory();

            Debug.Log(
                $"Depodaki Wood: {targetStorage.GetAmount("Wood")}"
            );
        }
    }
}
