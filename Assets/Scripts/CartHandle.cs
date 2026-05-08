using UnityEngine;

// Placed on the cart's handle trigger. Player aims crosshair at handle and holds [E] to push.
public class CartHandle : MonoBehaviour, IInteractable
{
    public Rigidbody cartRb;
    public float pushForce = 20f;

    private Camera playerCam;

    void Start() => playerCam = Camera.main;

    public void Interact() { }
    public string GetHint() => "push cart";

    public void HoldPush()
    {
        if (cartRb == null || playerCam == null) return;
        Vector3 dir = Vector3.ProjectOnPlane(playerCam.transform.forward, Vector3.up).normalized;
        cartRb.AddForce(dir * pushForce, ForceMode.Force);
    }
}
