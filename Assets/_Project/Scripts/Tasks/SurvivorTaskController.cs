
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SurvivorMovement))]
public class SurvivorTaskController : MonoBehaviour
{
    private readonly Queue<SurvivorTask> taskQueue = new();

    private SurvivorMovement movement;

    public SurvivorTask CurrentTask { get; private set; }

    public int QueuedTaskCount => taskQueue.Count;

    private void Awake()
    {
        movement = GetComponent<SurvivorMovement>();
    }

    public void AddTask(SurvivorTask task)
    {
        if (task == null)
            return;

        taskQueue.Enqueue(task);
        StartNextTask();
    }

    private void StartNextTask()
    {
        if (CurrentTask != null || taskQueue.Count == 0)
            return;

        CurrentTask = taskQueue.Dequeue();
        CurrentTask.State = TaskState.InProgress;

        Debug.Log($"{gameObject.name}: {CurrentTask.Type} görevi başladı.");

        if (CurrentTask.Type == TaskType.Move ||
            CurrentTask.Type == TaskType.GatherResource ||
            CurrentTask.Type == TaskType.DeliverResource)
        {
            movement.MoveTo(CurrentTask.TargetPosition);
        }
    }

    private void Update()
    {
        if (CurrentTask == null || movement == null)
            return;

        if (!movement.HasReachedDestination())
            return;

        switch (CurrentTask.Type)
        {
            case TaskType.Move:
                CompleteCurrentTask();
                break;

            case TaskType.GatherResource:
                ExecuteGatherTask();
                break;

            case TaskType.DeliverResource:
                ExecuteDeliverTask();
                break;
        }
    }

    private void ExecuteGatherTask()
    {
        if (CurrentTask.TargetObject == null)
        {
            FailCurrentTask("Kaynak hedefi bulunamadı.");
            return;
        }

        ResourceNode resource =
            CurrentTask.TargetObject.GetComponent<ResourceNode>();

        SurvivorInventory inventory =
            GetComponent<SurvivorInventory>();

        if (resource == null || inventory == null)
        {
            FailCurrentTask("Kaynak veya envanter bileşeni bulunamadı.");
            return;
        }

        int gathered = resource.Gather(CurrentTask.RequestedAmount);

        if (gathered <= 0)
        {
            FailCurrentTask("Kaynaktan toplama yapılamadı.");
            return;
        }

        inventory.AddResource(resource.ResourceName, gathered);

        Debug.Log(
            $"{gameObject.name}: {gathered} birim {resource.ResourceName} topladı."
        );

        CompleteCurrentTask();
    }

    private void ExecuteDeliverTask()
    {
        if (CurrentTask.TargetObject == null)
        {
            FailCurrentTask("Depo hedefi bulunamadı.");
            return;
        }

        ResourceStorage storage =
            CurrentTask.TargetObject.GetComponent<ResourceStorage>();

        SurvivorInventory inventory =
            GetComponent<SurvivorInventory>();

        if (storage == null || inventory == null)
        {
            FailCurrentTask("Depo veya envanter bileşeni bulunamadı.");
            return;
        }

        string resourceName = CurrentTask.ResourceName;

        int requestedAmount = CurrentTask.RequestedAmount;

        int availableAmount = inventory.GetAmount(resourceName);

        int amountToDeliver = Mathf.Min(
            requestedAmount,
            availableAmount
        );

        int storedAmount = storage.StoreResource(
            resourceName,
            amountToDeliver
        );

        if (storedAmount <= 0)
        {
            FailCurrentTask("Depoya kaynak teslim edilemedi.");
            return;
        }

        inventory.RemoveResource(resourceName, storedAmount);

        Debug.Log(
            $"{gameObject.name}: {storedAmount} {resourceName} depoya teslim edildi."
        );

        CompleteCurrentTask();
    }

    private void FailCurrentTask(string reason)
    {
        if (CurrentTask == null)
            return;

        CurrentTask.State = TaskState.Failed;

        Debug.LogWarning($"{gameObject.name}: {reason}");

        CurrentTask = null;
        StartNextTask();
    }

    public void CompleteCurrentTask()
    {
        if (CurrentTask == null)
            return;

        CurrentTask.State = TaskState.Completed;

        Debug.Log($"{gameObject.name}: Görev tamamlandı.");

        CurrentTask = null;
        StartNextTask();
    }

    public void CancelCurrentTask()
    {
        if (CurrentTask == null)
            return;

        CurrentTask.State = TaskState.Cancelled;

        Debug.Log($"{gameObject.name}: Görev iptal edildi.");

        CurrentTask = null;
        StartNextTask();
    }

    public void CancelAllTasks()
    {
        if (CurrentTask != null)
        {
            CurrentTask.State = TaskState.Cancelled;
            CurrentTask = null;
        }

        while (taskQueue.Count > 0)
        {
            SurvivorTask task = taskQueue.Dequeue();
            task.State = TaskState.Cancelled;
        }

        Debug.Log($"{gameObject.name}: Tüm görevler iptal edildi.");
    }
}
