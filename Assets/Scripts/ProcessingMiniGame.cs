using UnityEngine;

// Space-mash mini-game: fills a progress bar; spawns the component on completion
public class ProcessingMiniGame : MonoBehaviour
{
    public static ProcessingMiniGame Instance { get; private set; }

    [Header("Tuning")]
    public float requiredProgress  = 100f;
    public float progressPerPress  = 22f;
    public float progressDecayRate = 8f;  // per second

    private bool            isActive      = false;
    private float           currentProgress;
    private BabyComponentData pendingData;
    private Vector3         pendingSpawnPos;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    public void StartMiniGame(BabyComponentData data, Vector3 spawnPos)
    {
        if (isActive)
        {
            Debug.Log("[MiniGame] Already running – finish current first.");
            return;
        }
        pendingData     = data;
        pendingSpawnPos = spawnPos;
        currentProgress = 0f;
        isActive        = true;
        Debug.Log($"[MiniGame] Started for {data.componentName}. Mash SPACE to fill bar!");
        UIManager.Instance?.ShowMiniGame(true, 0f, requiredProgress);
    }

    void Update()
    {
        if (!isActive) return;

        if (Input.GetKeyDown(KeyCode.Space))
            currentProgress += progressPerPress;

        currentProgress -= progressDecayRate * Time.deltaTime;
        currentProgress  = Mathf.Clamp(currentProgress, 0f, requiredProgress);

        UIManager.Instance?.ShowMiniGame(true, currentProgress, requiredProgress);

        if (currentProgress >= requiredProgress)
            Complete();
    }

    void Complete()
    {
        isActive = false;
        Debug.Log($"[MiniGame] Complete! Spawning {pendingData.componentName}");
        UIManager.Instance?.ShowMiniGame(false, 0f, requiredProgress);

        // Spend budget (may trigger BudgetWarning)
        BudgetSystem.Instance?.Spend(pendingData.budgetCost);

        // Spawn physical component
        ComponentSpawner.Instance?.SpawnComponent(pendingData, pendingSpawnPos);

        // Sparkle effect at spawn position
        GetComponent<EffectEventTrigger>()?.PlayEffect(pendingSpawnPos);
    }
}
