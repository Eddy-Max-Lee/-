using UnityEngine;

// Attached to SoulInputGate; evaluates cart contents when the cart rolls in
public class EvaluationSystem : MonoBehaviour
{
    public CartContainer cartContainer; // set by scene builder or Inspector

    void OnTriggerEnter(Collider other)
    {
        // Fire when the cart body (or a child with CartController) enters the gate
        if (other.GetComponent<CartController>() != null ||
            other.GetComponentInParent<CartController>() != null)
        {
            Evaluate();
        }
    }

    public void Evaluate()
    {
        var gm = GameManager.Instance;
        if (gm == null) return;

        var state = gm.CurrentState;
        if (state != GameState.InProduction && state != GameState.BudgetWarning)
        {
            Debug.Log("[EvaluationSystem] Gate triggered but not in production state – ignored.");
            return;
        }

        var cart  = cartContainer != null ? cartContainer : CartContainer.Instance;
        var order = OrderManager.Instance?.CurrentOrder;
        if (cart == null || order == null)
        {
            Debug.LogWarning("[EvaluationSystem] Missing cart or order reference!");
            return;
        }

        gm.SetState(GameState.Evaluating);

        int brainCount = 0, heartCount = 0;
        int totalIntel = 0, totalAth = 0;

        foreach (var c in cart.ContainedComponents)
        {
            if (c == null) continue;
            switch (c.data.componentType)
            {
                case ComponentType.Brain:
                    brainCount++;
                    totalIntel += c.data.intelligence;
                    break;
                case ComponentType.Heart:
                    heartCount++;
                    break;
                case ComponentType.Limb:
                    totalAth += c.data.athletic;
                    break;
            }
        }

        Debug.Log($"[EvaluationSystem] Brains:{brainCount} Hearts:{heartCount} INT:{totalIntel} ATH:{totalAth}");

        // Rule 1 & 2 – missing core
        if (heartCount == 0 || brainCount == 0)
        {
            Debug.Log("[EvaluationSystem] Missing core -> GameOver_Failed");
            gm.SetState(GameState.GameOver_Failed); return;
        }

        // Rule 3 & 4 – duplicate core
        if (brainCount > 1 || heartCount > 1)
        {
            Debug.Log("[EvaluationSystem] Duplicate core -> Success_Deformed");
            gm.SetState(GameState.Success_Deformed); return;
        }

        // Attribute matching (20% tolerance)
        float intelTolerance = Mathf.Max(order.targetIntelligence * 0.2f, 1f);
        float athTolerance   = Mathf.Max(order.targetAthletic   * 0.2f, 1f);

        bool intelOk = Mathf.Abs(totalIntel - order.targetIntelligence) <= intelTolerance;
        bool athOk   = order.targetAthletic == 0
                       ? totalAth == 0
                       : Mathf.Abs(totalAth - order.targetAthletic) <= athTolerance;

        if (intelOk && athOk)
        {
            Debug.Log("[EvaluationSystem] Perfect match -> Success_Excellent");
            gm.SetState(GameState.Success_Excellent);
        }
        else if (Mathf.Abs(totalIntel - order.targetIntelligence) <= order.targetIntelligence * 0.35f)
        {
            Debug.Log("[EvaluationSystem] Close match -> Success_Normal");
            gm.SetState(GameState.Success_Normal);
        }
        else
        {
            Debug.Log("[EvaluationSystem] Poor match -> Success_Deformed");
            gm.SetState(GameState.Success_Deformed);
        }
    }
}
