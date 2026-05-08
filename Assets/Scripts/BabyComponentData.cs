using UnityEngine;

public enum ComponentType { Brain, Limb, Skin, Heart }

// ScriptableObject definition for each type of baby component
[CreateAssetMenu(fileName = "NewComponent", menuName = "BabyDelivery/Component")]
public class BabyComponentData : ScriptableObject
{
    public string componentName;
    public ComponentType componentType;
    public int intelligence;
    public int athletic;
    public int beauty;
    public int budgetCost;
    public float weight;
    public bool isCoreComponent;
}

// MonoBehaviour stamped onto every spawned physical component object
public class BabyComponent : MonoBehaviour
{
    public BabyComponentData data;
}
