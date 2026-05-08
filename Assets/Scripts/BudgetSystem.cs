using UnityEngine;

public class BudgetSystem : MonoBehaviour
{
    public static BudgetSystem Instance { get; private set; }

    public int TotalBudget { get; private set; }
    public int SpentBudget { get; private set; }
    public int RemainingBudget => TotalBudget - SpentBudget;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void StartOrder(int budget)
    {
        TotalBudget = budget;
        SpentBudget = 0;
        Debug.Log($"[BudgetSystem] Order budget set to {budget}");
        UIManager.Instance?.UpdateBudget(TotalBudget, SpentBudget);
    }

    // Returns true; overspending is allowed but triggers BudgetWarning state
    public void Spend(int amount)
    {
        SpentBudget += amount;
        Debug.Log($"[BudgetSystem] Spent {amount} | Total: {SpentBudget}/{TotalBudget}");
        UIManager.Instance?.UpdateBudget(TotalBudget, SpentBudget);

        if (SpentBudget > TotalBudget)
        {
            var state = GameManager.Instance?.CurrentState;
            if (state == GameState.InProduction)
            {
                Debug.Log("[BudgetSystem] BUDGET EXCEEDED -> BudgetWarning");
                GameManager.Instance?.SetState(GameState.BudgetWarning);
            }
        }
    }

    public void Reset()
    {
        TotalBudget = 0;
        SpentBudget = 0;
        UIManager.Instance?.UpdateBudget(0, 0);
    }
}
