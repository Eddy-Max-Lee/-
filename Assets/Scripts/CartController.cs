using UnityEngine;

// Identity script for the cart; exposes drag control for OverweightDestroyer
[RequireComponent(typeof(Rigidbody))]
public class CartController : MonoBehaviour
{
    private Rigidbody rb;
    private float normalDrag = 1.2f;
    private float overweightDrag = 8f;

    void Awake() => rb = GetComponent<Rigidbody>();

    public void SetOverweightDrag(bool overweight)
    {
        rb.drag = overweight ? overweightDrag : normalDrag;
    }
}
