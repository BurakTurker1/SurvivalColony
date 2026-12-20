
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SurvivorMovement : MonoBehaviour
{
    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    public void MoveTo(Vector3 destination)
    {
        if (agent == null)
            return;

        if (agent.isOnNavMesh)
        {
            agent.SetDestination(destination);
        }
        else
        {
            Debug.LogWarning("Survivor NavMesh üzerinde değil!");
        }
    }
}
