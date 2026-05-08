using UnityEngine;
using System.Collections.Generic;

// Trigger collider that tracks which BabyComponent objects are currently inside the cart
public class CartContainer : MonoBehaviour
{
    public static CartContainer Instance { get; private set; }

    public List<BabyComponent> ContainedComponents { get; } = new List<BabyComponent>();

    void Awake()
    {
        if (Instance != null && Instance != this) return;
        Instance = this;
    }

    void OnTriggerEnter(Collider other)
    {
        var comp = other.GetComponent<BabyComponent>();
        if (comp == null || ContainedComponents.Contains(comp)) return;

        ContainedComponents.Add(comp);
        Debug.Log($"[CartContainer] + {comp.data.componentName} | Count: {ContainedComponents.Count}");
        UIManager.Instance?.UpdateCartContents(ContainedComponents);

        // Check overweight after adding
        GetComponentInParent<OverweightDestroyer>()?.CheckWeight();
    }

    void OnTriggerExit(Collider other)
    {
        var comp = other.GetComponent<BabyComponent>();
        if (comp == null) return;

        ContainedComponents.Remove(comp);
        Debug.Log($"[CartContainer] - {comp.data.componentName} | Count: {ContainedComponents.Count}");
        UIManager.Instance?.UpdateCartContents(ContainedComponents);
    }

    public float GetTotalWeight()
    {
        float total = 0f;
        foreach (var c in ContainedComponents)
            if (c != null) total += c.data.weight;
        return total;
    }

    public void ClearAll()
    {
        // Destroy spawned component objects; keep the list clean
        foreach (var c in ContainedComponents)
            if (c != null) Destroy(c.gameObject);
        ContainedComponents.Clear();
        UIManager.Instance?.UpdateCartContents(ContainedComponents);
    }
}
