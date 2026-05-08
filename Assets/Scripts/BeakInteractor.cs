using UnityEngine;

// Implemented by any object the player can interact with via [E] tap
public interface IInteractable
{
    void Interact();
    string GetHint();
}

// Raycast from camera centre; [E] TAP fires IInteractable.Interact().
// Physics seize (LMB / E hold) is handled separately by BeakGrabber.
public class BeakInteractor : MonoBehaviour
{
    public Camera cam;
    public float interactRange = 5f;

    private IInteractable currentInteractable;

    void Awake()
    {
        if (cam == null) cam = GetComponent<Camera>();
    }

    void Update()
    {
        currentInteractable = null;

        if (cam != null)
        {
            Ray ray = new Ray(cam.transform.position, cam.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactRange,
                                Physics.AllLayers, QueryTriggerInteraction.Collide))
            {
                currentInteractable = hit.collider.GetComponent<IInteractable>();
            }
        }

        UIManager.Instance?.ShowHint(
            currentInteractable != null ? $"[E] {currentInteractable.GetHint()}" : "");

        if (currentInteractable != null && Input.GetKeyDown(KeyCode.E))
            currentInteractable.Interact();
    }
}
