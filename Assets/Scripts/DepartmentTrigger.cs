using UnityEngine;

// Attached to each department's trigger zone; starts the mini-game when player presses [E]
public class DepartmentTrigger : MonoBehaviour, IInteractable
{
    [Header("Department Config")]
    public ComponentType componentType; // which type this department produces
    public Transform spawnPoint;

    // Runtime data built in Start() – no ScriptableAsset needed for MVP
    private BabyComponentData componentData;

    void Start()
    {
        componentData = ScriptableObject.CreateInstance<BabyComponentData>();
        PopulateData(componentData, componentType);
    }

    static void PopulateData(BabyComponentData d, ComponentType t)
    {
        switch (t)
        {
            case ComponentType.Brain:
                d.componentName = "NormalBrain"; d.componentType = ComponentType.Brain;
                d.intelligence = 10; d.budgetCost = 15; d.weight = 1f; d.isCoreComponent = true;
                break;
            case ComponentType.Heart:
                d.componentName = "Heart"; d.componentType = ComponentType.Heart;
                d.budgetCost = 20; d.weight = 1.5f; d.isCoreComponent = true;
                break;
            case ComponentType.Limb:
                d.componentName = "LongLeg"; d.componentType = ComponentType.Limb;
                d.athletic = 20; d.budgetCost = 25; d.weight = 3f; d.isCoreComponent = false;
                break;
            case ComponentType.Skin:
                d.componentName = "SkinPaintCan"; d.componentType = ComponentType.Skin;
                d.beauty = 10; d.budgetCost = 10; d.weight = 1f; d.isCoreComponent = false;
                break;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        GetComponent<AudioEventTrigger>()?.PlayAudio();
        Debug.Log($"[DepartmentTrigger] Player entered {componentType} department.");
    }

    void OnTriggerExit(Collider other) { }

    // IInteractable
    public void Interact()
    {
        var state = GameManager.Instance?.CurrentState;
        if (state != GameState.InProduction && state != GameState.BudgetWarning)
        {
            Debug.Log("[DepartmentTrigger] Not in production – accept an order first.");
            return;
        }
        Vector3 pos = spawnPoint != null ? spawnPoint.position : transform.position + Vector3.up * 2f;
        ProcessingMiniGame.Instance?.StartMiniGame(componentData, pos);
    }

    public string GetHint() => $"Process {componentType} component";
}
