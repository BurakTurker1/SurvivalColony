
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SurvivorMovement))]
public class SurvivorTaskController : MonoBehaviour
{
    private readonly Queue<SurvivorTask> taskQueue = new();

    private SurvivorMovement movement;
    private SurvivorWorkPriority workPriority;

    public SurvivorTask CurrentTask { get; private set; }

    [Header("Automatic Work")]
    [SerializeField] private ResourceNode[] automaticWoodSources;
    [SerializeField] private ResourceStorage automaticStorage;
    [SerializeField] private int automaticWorkAmount = 5;

    [Header("Automatic Work Settings")]
    [SerializeField] private float automaticWorkCheckInterval = 3f;

    private float nextAutomaticWorkCheck;

    public int QueuedTaskCount => taskQueue.Count;

    private void Awake()
    {
        movement = GetComponent<SurvivorMovement>();
        workPriority = GetComponent<SurvivorWorkPriority>();
    }

    private void Start()
    {
        StartNextTask();
    }

    private void Update()
    {
        if (CurrentTask == null)
        {
            if (taskQueue.Count > 0)
            {
                StartNextTask();
                return;
            }

            if (Time.time >= nextAutomaticWorkCheck)
            {
                nextAutomaticWorkCheck =
                    Time.time + automaticWorkCheckInterval;

                TryAssignAutomaticTask();

                if (taskQueue.Count > 0)
                    StartNextTask();
            }

            return;
        }

        if (movement == null)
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
                // Teslimat yalnızca depo Trigger alanına girince yapılır.
                break;
        }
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
        if (CurrentTask != null)
            return;

        if (taskQueue.Count == 0)
            TryAssignAutomaticTask();

        if (taskQueue.Count == 0)
            return;

        CurrentTask = taskQueue.Dequeue();
        CurrentTask.State = TaskState.InProgress;

        Debug.Log(
            $"{gameObject.name}: {CurrentTask.Type} görevi başladı."
        );

        movement.MoveTo(CurrentTask.TargetPosition);
    }

    private void TryAssignAutomaticTask()
    {
        if (workPriority == null)
        {
            Debug.LogWarning(
                $"{gameObject.name}: SurvivorWorkPriority bulunamadı!"
            );
            return;
        }

        SurvivorInventory inventory =
            GetComponent<SurvivorInventory>();

        if (inventory == null)
            return;

        int gatherPriority =
            workPriority.GetPriority(TaskType.GatherResource);

        int deliverPriority =
            workPriority.GetPriority(TaskType.DeliverResource);

        int woodAmount = inventory.GetAmount("Wood");

        // Öncelik teslimattaysa önce depoya git.
        if (woodAmount > 0 &&
            deliverPriority > 0 &&
            deliverPriority >= gatherPriority &&
            automaticStorage != null)
        {
            EnqueueDeliveryTask(woodAmount);
            return;
        }

        // Uygun ağaç bul ve toplama görevi oluştur.
        if (gatherPriority > 0 && automaticWoodSources != null)
        {
            foreach (ResourceNode source in automaticWoodSources)
            {
                if (source == null || source.AvailableAmount <= 0)
                    continue;

                taskQueue.Enqueue(new SurvivorTask(
                    TaskType.GatherResource,
                    source.transform.position,
                    source.gameObject,
                    automaticWorkAmount,
                    "Wood"
                ));

                return;
            }
        }

        // Toplanacak kaynak kalmadıysa eldeki Wood'u teslim et.
        if (woodAmount > 0 &&
            deliverPriority > 0 &&
            automaticStorage != null)
        {
            EnqueueDeliveryTask(woodAmount);
            return;
        }

        Debug.Log(
            $"{gameObject.name}: Uygun otomatik iş bulunamadı. Boşta bekliyor."
        );
    }

    private void EnqueueDeliveryTask(int amount)
    {
        if (automaticStorage == null || amount <= 0)
            return;

        taskQueue.Enqueue(new SurvivorTask(
            TaskType.DeliverResource,
            automaticStorage.transform.position,
            automaticStorage.gameObject,
            amount,
            "Wood"
        ));
    }

    private void OnTriggerEnter(Collider other)
    {
        TryDeliverFromTrigger(other);
    }

    private void OnTriggerStay(Collider other)
    {
        // Trigger alanında bulunuyorsa teslimatı kontrol et.
        TryDeliverFromTrigger(other);
    }

    private void TryDeliverFromTrigger(Collider other)
    {
        if (CurrentTask == null)
            return;

        if (CurrentTask.Type != TaskType.DeliverResource)
            return;

        ResourceStorage storage =
            other.GetComponent<ResourceStorage>();

        if (storage == null)
            storage = other.GetComponentInParent<ResourceStorage>();

        if (storage == null)
            return;

        if (CurrentTask.TargetObject != storage.gameObject)
            return;

        Debug.Log(
            $"{gameObject.name}: Depo alanına girdi. Teslimat başlıyor."
        );

        ExecuteDeliverTask();
    }

    private void ExecuteGatherTask()
    {
        if (CurrentTask == null ||
            CurrentTask.TargetObject == null)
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
            FailCurrentTask(
                "Kaynak veya envanter bileşeni bulunamadı."
            );
            return;
        }

        int gathered =
            resource.Gather(CurrentTask.RequestedAmount);

        if (gathered <= 0)
        {
            FailCurrentTask("Kaynaktan toplama yapılamadı.");
            return;
        }

        inventory.AddResource(resource.ResourceName, gathered);

        Debug.Log(
            $"{gameObject.name}: {gathered} birim " +
            $"{resource.ResourceName} topladı."
        );

        CompleteCurrentTask();
    }

    private void ExecuteDeliverTask()
    {
        if (CurrentTask == null ||
            CurrentTask.TargetObject == null)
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
            FailCurrentTask(
                "Depo veya envanter bileşeni bulunamadı."
            );
            return;
        }

        string resourceName = CurrentTask.ResourceName;

        int availableAmount =
            inventory.GetAmount(resourceName);

        int amountToDeliver = Mathf.Min(
            CurrentTask.RequestedAmount,
            availableAmount
        );

        int storedAmount = storage.StoreResource(
            resourceName,
            amountToDeliver
        );

        if (storedAmount <= 0)
        {
            FailCurrentTask(
                "Depoya kaynak teslim edilemedi."
            );
            return;
        }

        inventory.RemoveResource(resourceName, storedAmount);

        Debug.Log(
            $"{gameObject.name}: {storedAmount} {resourceName} " +
            "depoya teslim edildi."
        );

        CompleteCurrentTask();
    }

    private void FailCurrentTask(string reason)
    {
        if (CurrentTask == null)
            return;

        CurrentTask.State = TaskState.Failed;

        Debug.LogWarning(
            $"{gameObject.name}: {reason}"
        );

        CurrentTask = null;
        StartNextTask();
    }

    public void CompleteCurrentTask()
    {
        if (CurrentTask == null)
            return;

        CurrentTask.State = TaskState.Completed;

        Debug.Log(
            $"{gameObject.name}: Görev tamamlandı."
        );

        CurrentTask = null;
        StartNextTask();
    }

    public void CancelCurrentTask()
    {
        if (CurrentTask == null)
            return;

        CurrentTask.State = TaskState.Cancelled;

        Debug.Log(
            $"{gameObject.name}: Görev iptal edildi."
        );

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

        Debug.Log(
            $"{gameObject.name}: Tüm görevler iptal edildi."
        );
    }
}
