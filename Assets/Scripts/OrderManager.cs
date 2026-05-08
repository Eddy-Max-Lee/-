using UnityEngine;
using System.Collections.Generic;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance { get; private set; }

    public List<OrderData> allOrders = new List<OrderData>();
    public OrderData CurrentOrder { get; private set; }

    private int orderIndex = 0;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (allOrders.Count == 0)
            CreateDefaultOrders();
    }

    void CreateDefaultOrders()
    {
        // Order A – smart athletic baby, tight budget
        var a = ScriptableObject.CreateInstance<OrderData>();
        a.orderName = "Order A"; a.targetIntelligence = 50; a.targetAthletic = 20;
        a.requiredBrainCount = 1; a.requiredHeartCount = 1; a.budget = 100;

        // Order B – modest baby, low budget
        var b = ScriptableObject.CreateInstance<OrderData>();
        b.orderName = "Order B"; b.targetIntelligence = 10; b.targetAthletic = 20;
        b.requiredBrainCount = 1; b.requiredHeartCount = 1; b.budget = 60;

        // Order C – genius only, mid budget
        var c = ScriptableObject.CreateInstance<OrderData>();
        c.orderName = "Order C"; c.targetIntelligence = 50; c.targetAthletic = 0;
        c.requiredBrainCount = 1; c.requiredHeartCount = 1; c.budget = 80;

        allOrders.Add(a); allOrders.Add(b); allOrders.Add(c);
        Debug.Log("[OrderManager] Default orders created.");
    }

    public void AcceptNextOrder()
    {
        if (GameManager.Instance?.CurrentState != GameState.WaitingOrder)
        {
            Debug.Log("[OrderManager] Can't accept order – not in WaitingOrder state.");
            return;
        }
        if (allOrders.Count == 0) { Debug.LogWarning("[OrderManager] No orders!"); return; }

        CurrentOrder = allOrders[orderIndex % allOrders.Count];
        orderIndex++;

        Debug.Log($"[OrderManager] Accepted: {CurrentOrder.orderName} | Budget: {CurrentOrder.budget} | INT:{CurrentOrder.targetIntelligence} ATH:{CurrentOrder.targetAthletic}");
        BudgetSystem.Instance?.StartOrder(CurrentOrder.budget);
        UIManager.Instance?.UpdateOrder(CurrentOrder);
        GameManager.Instance?.SetState(GameState.InProduction);
    }
}
