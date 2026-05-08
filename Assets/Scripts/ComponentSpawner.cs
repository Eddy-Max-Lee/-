using UnityEngine;

// Creates physical baby component GameObjects using Unity primitives
public class ComponentSpawner : MonoBehaviour
{
    public static ComponentSpawner Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(this); return; }
        Instance = this;
    }

    public GameObject SpawnComponent(BabyComponentData data, Vector3 position)
    {
        GameObject go = CreatePrimitive(data.componentType);
        go.name = data.componentName;
        go.transform.position = position;

        // Scale down to fit inside cart and feel like actual baby organs
        go.transform.localScale = ScaleForType(data.componentType);

        // Physics
        var rb = go.AddComponent<Rigidbody>();
        rb.mass = data.weight;
        rb.drag = 0.4f;

        // Low-friction material so components slide on cart floor
        var pm = new PhysicMaterial();
        pm.name            = data.componentName + "_Mat";
        pm.dynamicFriction = 0.1f;
        pm.staticFriction  = 0.1f;
        pm.bounciness      = 0.15f;
        go.GetComponent<Collider>().material = pm;

        // Identity stamp
        var comp = go.AddComponent<BabyComponent>();
        comp.data = data;

        // Color by type
        var rend = go.GetComponent<Renderer>();
        if (rend != null)
            rend.material.color = ColorForType(data);

        Debug.Log($"[ComponentSpawner] Spawned {data.componentName} at {position}");
        return go;
    }

    static Vector3 ScaleForType(ComponentType type)
    {
        switch (type)
        {
            case ComponentType.Brain:  return new Vector3(0.32f, 0.32f, 0.32f);
            case ComponentType.Heart:  return new Vector3(0.28f, 0.28f, 0.28f);
            case ComponentType.Limb:   return new Vector3(0.18f, 0.55f, 0.18f);
            case ComponentType.Skin:   return new Vector3(0.18f, 0.38f, 0.18f);
            default:                   return new Vector3(0.30f, 0.30f, 0.30f);
        }
    }

    static GameObject CreatePrimitive(ComponentType type)
    {
        switch (type)
        {
            case ComponentType.Brain:  return GameObject.CreatePrimitive(PrimitiveType.Sphere);
            case ComponentType.Heart:  return GameObject.CreatePrimitive(PrimitiveType.Sphere);
            case ComponentType.Limb:   return GameObject.CreatePrimitive(PrimitiveType.Capsule);
            case ComponentType.Skin:   return GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            default:                   return GameObject.CreatePrimitive(PrimitiveType.Cube);
        }
    }

    static Color ColorForType(BabyComponentData data)
    {
        switch (data.componentType)
        {
            case ComponentType.Brain:
                return data.intelligence >= 50
                    ? new Color(1f, 0.85f, 0f)         // golden yellow
                    : new Color(0.85f, 0.75f, 0.65f);  // pinkish-grey
            case ComponentType.Heart: return new Color(0.9f, 0.15f, 0.15f);
            case ComponentType.Limb:  return new Color(0.3f, 0.8f, 0.3f);
            case ComponentType.Skin:  return new Color(0.4f, 0.85f, 0.9f);
            default:                  return Color.white;
        }
    }
}
