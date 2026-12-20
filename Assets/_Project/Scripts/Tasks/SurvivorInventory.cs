
using System.Collections.Generic;
using UnityEngine;

public class SurvivorInventory : MonoBehaviour
{
    private readonly Dictionary<string, int> resources = new();

    public IReadOnlyDictionary<string, int> Resources => resources;

    public int GetAmount(string resourceName)
    {
        if (resources.TryGetValue(resourceName, out int amount))
            return amount;

        return 0;
    }

    public void AddResource(string resourceName, int amount)
    {
        if (string.IsNullOrWhiteSpace(resourceName) || amount <= 0)
            return;

        if (!resources.ContainsKey(resourceName))
            resources[resourceName] = 0;

        resources[resourceName] += amount;

        Debug.Log(
            $"{gameObject.name} envanteri: {amount} {resourceName} eklendi. Toplam: {resources[resourceName]}"
        );
    }

public int RemoveResource(string resourceName, int requestedAmount)
{
    if (string.IsNullOrWhiteSpace(resourceName) || requestedAmount <= 0)
        return 0;

    if (!resources.TryGetValue(resourceName, out int currentAmount))
        return 0;

    int removedAmount = Mathf.Min(requestedAmount, currentAmount);

    resources[resourceName] -= removedAmount;

    if (resources[resourceName] <= 0)
        resources.Remove(resourceName);

    Debug.Log(
        $"{gameObject.name} envanteri: {removedAmount} {resourceName} çıkarıldı."
    );

    return removedAmount;
}



public void PrintInventory()
{
    Debug.Log($"{gameObject.name} - Envanter:");

    if (resources.Count == 0)
    {
        Debug.Log($"{gameObject.name}: Envanter boş.");
        return;
    }

    foreach (var resource in resources)
    {
        Debug.Log($"{resource.Key}: {resource.Value}");
    }
}

}
