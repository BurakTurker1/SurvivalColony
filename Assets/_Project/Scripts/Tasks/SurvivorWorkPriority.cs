
using UnityEngine;

[DisallowMultipleComponent]
public class SurvivorWorkPriority : MonoBehaviour
{
    [Header("Work Priorities")]
    [SerializeField, Range(0, 5)]
    private int gatherWoodPriority = 3;

    [SerializeField, Range(0, 5)]
    private int deliverResourcePriority = 4;

    public int GatherWoodPriority => gatherWoodPriority;
    public int DeliverResourcePriority => deliverResourcePriority;

    public int GetPriority(TaskType taskType)
    {
        switch (taskType)
        {
            case TaskType.GatherResource:
                return gatherWoodPriority;

            case TaskType.DeliverResource:
                return deliverResourcePriority;

            default:
                return 0;
        }
    }
}
