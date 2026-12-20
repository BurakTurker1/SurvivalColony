
using System.Collections.Generic;
using UnityEngine;

public class ResourceStorage : MonoBehaviour
{
    private readonly Dictionary<string, int> resources = new();

    [SerializeField] private int maxCapacity = 500;

    public int MaxCapacity => maxCapacity;

    public int TotalAmount
    {
        get
        {
            int total = 0;

            foreach (var resource in resources)
                total += resource.Value;

            return total;
        }
    }

    public int GetAmount(string resourceName)
    {
        return resources.TryGetValue(resourceName, out int amount)
            ? amount
            : 0;
    }

    public int StoreResource(string resourceName, int amount)
    {
        if (string.IsNullOrWhiteSpace(resourceName) || amount <= 0)
            return 0;

        int remainingCapacity = maxCapacity - TotalAmount;
        int storedAmount = Mathf.Min(amount, remainingCapacity);

        if (storedAmount <= 0)
            return 0;

        if (!resources.ContainsKey(resourceName))
            resources[resourceName] = 0;

        resources[resourceName] += storedAmount;

        Debug.Log(
            $"{gameObject.name}: {storedAmount} {resourceName} depolandı. Toplam: {TotalAmount}/{maxCapacity}"
        );

        return storedAmount;
    }
}
