using UnityEngine;

// Hold LMB to seize any solid Rigidbody with the beak.
// The grabbed object is pinned at the beak tip (anchor) each physics step — no spring lag.
// [E] tap for IInteractable is handled separately by BeakInteractor.
public class BeakGrabber : MonoBehaviour
{
    public float grabRange    = 3f;
    public float sphereRadius = 0.3f;

    private Rigidbody heldRb;
    private Transform anchor;

    void Awake()
    {
        var a = new GameObject("BeakAnchor");
        a.transform.SetParent(transform);
        a.transform.localPosition = new Vector3(0f, 0f, 1.2f); // beak tip, hides behind beak mesh
        anchor = a.transform;
    }

    void Update()
    {
        bool pressedNow = Input.GetMouseButtonDown(0);
        bool heldNow    = Input.GetMouseButton(0);

        if (pressedNow && heldRb == null)
            TryGrab();

        if (!heldNow)
            Release();
    }

    void FixedUpdate()
    {
        if (heldRb == null) return;

        // Drive the organ toward the beak tip via velocity so PhysX still resolves
        // wall collisions — unlike MovePosition which bypasses them.
        Vector3 delta = anchor.position - heldRb.position;
        heldRb.velocity        = Vector3.ClampMagnitude(delta / Time.fixedDeltaTime, 12f);
        heldRb.angularVelocity = Vector3.zero;
    }

    void TryGrab()
    {
        // Start from anchor (1.2 m forward) so the BeakCollider child is behind the cast origin
        // and Unity skips it (overlapping colliders are excluded from SphereCast results).
        if (!Physics.SphereCast(anchor.position, sphereRadius, transform.forward,
                out RaycastHit hit, grabRange,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return;

        var rb = hit.collider.attachedRigidbody;
        if (rb == null || rb.isKinematic) return;

        heldRb = rb;
    }

    void Release()
    {
        heldRb = null;
    }
}
