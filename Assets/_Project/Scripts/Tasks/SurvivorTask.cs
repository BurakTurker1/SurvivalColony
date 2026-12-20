
using System;
using UnityEngine;

public enum TaskType
{
    Move,
    GatherResource,
    DeliverResource
}

public enum TaskState
{
    Queued,
    InProgress,
    Completed,
    Cancelled,
    Failed
}

[Serializable]
public class SurvivorTask
{
    public TaskType Type;
    public TaskState State;

    public GameObject TargetObject;
    public Vector3 TargetPosition;

    public int RequestedAmount;
    public string ResourceName;

    public SurvivorTask(
        TaskType type,
        Vector3 targetPosition,
        GameObject targetObject = null,
        int requestedAmount = 0,
        string resourceName = "Wood")
    {
        Type = type;
        State = TaskState.Queued;

        TargetPosition = targetPosition;
        TargetObject = targetObject;

        RequestedAmount = requestedAmount;
        ResourceName = resourceName;
    }
}
