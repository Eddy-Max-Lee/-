using UnityEngine;

// ScriptableObject representing one customer order
[CreateAssetMenu(fileName = "NewOrder", menuName = "BabyDelivery/Order")]
public class OrderData : ScriptableObject
{
    public string orderName;
    public int targetIntelligence;
    public int targetAthletic;
    public int requiredBrainCount;
    public int requiredHeartCount;
    public int budget;
}
