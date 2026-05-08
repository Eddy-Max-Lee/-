using UnityEngine;

// IInteractable on the OrderBoard trigger zone – lets player accept the next order
public class OrderBoardTrigger : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        OrderManager.Instance?.AcceptNextOrder();
    }

    public string GetHint()
    {
        var state = GameManager.Instance?.CurrentState;
        if (state == GameState.WaitingOrder) return "Accept next order";
        if (state == GameState.InProduction || state == GameState.BudgetWarning)
            return "[Order already in progress — go to departments]";
        return "[Finish current order first]";
    }
}
