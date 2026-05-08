using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed        = 4f;
    public float mouseSensitivity = 2f;
    public float pushForce        = 18f; // force applied to Rigidbody objects on contact
    public Transform cameraTransform;

    private CharacterController cc;
    private float verticalRotation = 0f;
    private bool cursorLocked = true;

    void Awake() => cc = GetComponent<CharacterController>();

    void Start()
    {
        LockCursor(true);
        Debug.Log("[Pip Crookwing / 歪羽] WASD to move, Mouse to look, E to interact, Escape to unlock cursor.");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            LockCursor(!cursorLocked);

        if (!cursorLocked) return;

        // Mouse look
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(0f, mouseX, 0f);
        verticalRotation = Mathf.Clamp(verticalRotation - mouseY, -80f, 80f);
        if (cameraTransform != null)
            cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);

        // WASD movement
        Vector3 move = transform.right   * Input.GetAxis("Horizontal")
                     + transform.forward * Input.GetAxis("Vertical");
        move.y = 0f;
        cc.Move(move * moveSpeed * Time.deltaTime);
        cc.Move(Vector3.down * 9.81f * Time.deltaTime);
    }

    // CharacterController 撞到 Rigidbody 時推動它（讓身體可以推推車）
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        var rb = hit.collider.attachedRigidbody;
        if (rb == null || rb.isKinematic) return;
        if (hit.moveDirection.y < -0.3f) return; // 只推水平方向

        Vector3 pushDir = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
        rb.AddForce(pushDir * pushForce, ForceMode.Force);
    }

    void LockCursor(bool locked)
    {
        cursorLocked        = locked;
        Cursor.lockState    = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible      = !locked;
    }
}
