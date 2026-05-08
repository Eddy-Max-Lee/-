using UnityEngine;

// Monitors cart weight; destroys a non-core component if maxWeight is exceeded
public class OverweightDestroyer : MonoBehaviour
{
    public float maxWeight = 8f;
    public CartContainer cartContainer;

    public void CheckWeight()
    {
        if (cartContainer == null) return;

        float totalWeight = cartContainer.GetTotalWeight();
        Debug.Log($"[OverweightDestroyer] Cart weight: {totalWeight:F1}/{maxWeight}");

        if (totalWeight <= maxWeight) return;

        // ObjectEvent: sound the alarm
        Debug.Log("[OverweightDestroyer] OVERWEIGHT ALARM!");
        UIManager.Instance?.ShowHint("!! CART OVERWEIGHT – junk component destroyed !!");

        // Destroy the first non-core component found
        BabyComponent target = null;
        foreach (var c in cartContainer.ContainedComponents)
        {
            if (c != null && !c.data.isCoreComponent)
            {
                target = c;
                break;
            }
        }

        if (target != null)
        {
            Debug.Log($"[OverweightDestroyer] Destroyed non-core: {target.data.componentName}");
            Destroy(target.gameObject);
        }
        else
        {
            Debug.Log("[OverweightDestroyer] No non-core component to remove – warning only.");
        }

        GetComponent<CartController>()?.SetOverweightDrag(totalWeight > maxWeight);
    }
}
