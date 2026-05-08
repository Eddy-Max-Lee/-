using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Text;

// UIEvent hub – all UI updates go through this singleton
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("UI Text References (set by scene builder)")]
    public Text orderText;
    public Text budgetText;
    public Text cartContentsText;
    public Text stateText;
    public Text warningText;
    public Text hintText;
    public Text miniGameText;

    [Header("Mini-Game Progress Bar")]
    public Slider miniGameSlider;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    // UIEvent: order panel
    public void UpdateOrder(OrderData order)
    {
        if (orderText == null) return;
        orderText.text =
            $"=== {order.orderName} ===\n" +
            $"INT:{order.targetIntelligence}  ATH:{order.targetAthletic}\n" +
            $"Brain×{order.requiredBrainCount}  Heart×{order.requiredHeartCount}\n" +
            $"Budget: {order.budget}";
    }

    // UIEvent: budget panel
    public void UpdateBudget(int total, int spent)
    {
        if (budgetText == null) return;
        int remaining = total - spent;
        budgetText.text  = $"Budget: {remaining}/{total}";
        budgetText.color = remaining < 0 ? Color.red : Color.white;
    }

    // UIEvent: cart contents panel
    public void UpdateCartContents(List<BabyComponent> components)
    {
        if (cartContentsText == null) return;
        var sb = new StringBuilder("Cart:\n");
        if (components.Count == 0)
            sb.AppendLine("  (empty)");
        else
            foreach (var c in components)
                if (c != null) sb.AppendLine($"  • {c.data.componentName}");
        cartContentsText.text = sb.ToString();
    }

    // UIEvent: game state / result
    public void UpdateState(GameState state)
    {
        if (stateText != null)
            stateText.text = $"[{state}]";

        if (warningText == null) return;
        warningText.text = state switch
        {
            GameState.WaitingOrder     => "Go to Order Board → [E]",
            GameState.InProduction     => "",
            GameState.BudgetWarning    => "⚠ BUDGET EXCEEDED – production continues",
            GameState.Evaluating       => "Evaluating...",
            GameState.Success_Excellent => "★ EXCELLENT – Perfect baby delivered!",
            GameState.Success_Normal    => "✓ NORMAL – Acceptable baby delivered.",
            GameState.Success_Deformed  => "✗ DEFORMED – Defective baby noted.",
            GameState.GameOver_Failed   => "✗ FAILED – Missing core component!",
            _ => ""
        };
        warningText.color = state == GameState.GameOver_Failed ? Color.red
                          : state == GameState.Success_Excellent ? Color.yellow
                          : Color.white;
    }

    // Hint line (bottom centre)
    public void ShowHint(string msg)
    {
        if (hintText != null) hintText.text = msg;
    }

    // Mini-game progress bar + label
    public void ShowMiniGame(bool active, float progress, float max)
    {
        if (miniGameText != null)
            miniGameText.text = active ? $"SPACE × SPACE × SPACE   {progress:F0}/{max:F0}" : "";

        if (miniGameSlider != null)
        {
            miniGameSlider.gameObject.SetActive(active);
            if (active) miniGameSlider.value = max > 0f ? progress / max : 0f;
        }
    }
}
