
using UnityEngine;

public class ResourceNode : MonoBehaviour
{
    [SerializeField] private string resourceName = "Wood";
    [SerializeField] private int availableAmount = 100;

    public string ResourceName => resourceName;
    public int AvailableAmount => availableAmount;

    public int Gather(int requestedAmount)
    {
        if (requestedAmount <= 0 || availableAmount <= 0)
            return 0;

        int gatheredAmount = Mathf.Min(
            requestedAmount,
            availableAmount
        );

        availableAmount -= gatheredAmount;

        Debug.Log(
            $"{resourceName}: {gatheredAmount} toplandı. Kalan: {availableAmount}"
        );

        return gatheredAmount;
    }
}
