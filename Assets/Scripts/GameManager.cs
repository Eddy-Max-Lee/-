using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.WaitingOrder;

    // Scene references set by BabyDeliverySceneBuilder or Inspector
    public CartContainer CartContainer;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void SetState(GameState newState)
    {
        CurrentState = newState;
        Debug.Log($"[GameManager] State -> {newState}");
        UIManager.Instance?.UpdateState(newState);

        // Auto-reset after result screens
        if (newState == GameState.Success_Excellent ||
            newState == GameState.Success_Normal ||
            newState == GameState.Success_Deformed ||
            newState == GameState.GameOver_Failed)
        {
            Invoke(nameof(ResetForNextOrder), 4f);
        }
    }

    void ResetForNextOrder()
    {
        CartContainer?.ClearAll();
        BudgetSystem.Instance?.Reset();
        UIManager.Instance?.ShowHint("Walk to the Order Board and press [E] to accept a new order.");
        SetState(GameState.WaitingOrder);
        Debug.Log("[GameManager] Reset complete. Waiting for next order.");
    }
}
