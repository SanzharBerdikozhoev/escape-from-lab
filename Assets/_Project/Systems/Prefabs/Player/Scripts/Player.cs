using UnityEngine;
using UnityEngine.InputSystem;

// Simple first-person controller (draft, floor -4).
// Walking (WASD), looking (mouse), jumping (space), collisions via CharacterController.
[RequireComponent(typeof(CharacterController))]
public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 4f;               // metres per second
    public float jumpHeight = 1.2f;            // metres
    public float gravity = -9.81f;             // m/s^2

    [Header("Mouse")]
    public Transform cameraTransform;          // Main Camera, a child of the player
    public float mouseSensitivity = 0.1f;      // degrees per pixel

    [Header("Pushing")]
    public float pushForce = 10f;              // heavy objects move slower

    public Ladder Ladder { get; set; }         // set by the ladder trigger, null when off it

    CharacterController controller;
    float verticalVelocity;                    // speed up or down
    float cameraPitch;                         // camera rotation around the X axis

    void Start()
    {
        controller = GetComponent<CharacterController>();
        // Apply the sensitivity multiplier from the settings menu (1 = default)
        mouseSensitivity *= PlayerPrefs.GetFloat("MouseSensitivity", 1f);
        Cursor.lockState = CursorLockMode.Locked;  // keep the mouse in the centre
        Cursor.visible = false;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        // 1. LOOKING (rotation)
        Vector2 mouseDelta = mouse.delta.ReadValue() * mouseSensitivity;

        // Left/right: the whole body turns around the Y axis
        transform.Rotate(0f, mouseDelta.x, 0f);

        // Up/down: only the camera tilts around the X axis, clamped to +-85 degrees
        cameraPitch -= mouseDelta.y;
        cameraPitch = Mathf.Clamp(cameraPitch, -85f, 85f);
        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);

        // 2. DIRECTION (vectors)
        float x = 0f, z = 0f;
        if (keyboard.wKey.isPressed) z += 1f;
        if (keyboard.sKey.isPressed) z -= 1f;
        if (keyboard.dKey.isPressed) x += 1f;
        if (keyboard.aKey.isPressed) x -= 1f;

        // Combine the player's local axes in world coordinates
        Vector3 direction = transform.right * x + transform.forward * z;

        // Diagonals would be faster otherwise (length sqrt(2) instead of 1) -> normalise
        if (direction.sqrMagnitude > 1f) direction.Normalize();

        // 3. GRAVITY AND JUMPING, or climbing when on a ladder
        if (Ladder != null)
        {
            verticalVelocity = z * Ladder.ClimbSpeed;   // W up, S down, no gravity

            if (keyboard.spaceKey.wasPressedThisFrame)  // jump off the ladder
            {
                Ladder = null;
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
        else
        {
            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;    // press lightly into the ground

            if (controller.isGrounded && keyboard.spaceKey.wasPressedThisFrame)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity); // v = sqrt(2gh)

            verticalVelocity += gravity * Time.deltaTime;  // v = v + g*dt
        }

        // 4. MOVING (with collisions)
        Vector3 motion = direction * walkSpeed + Vector3.up * verticalVelocity;
        controller.Move(motion * Time.deltaTime);

        // Escape: release the mouse again
        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void Teleport(Vector3 position, Quaternion rotation)
    {
        controller.enabled = false;
        transform.SetPositionAndRotation(position, rotation);
        controller.enabled = true;

        verticalVelocity = 0f;
        cameraPitch = 0f;
        cameraTransform.localRotation = Quaternion.identity;
        Ladder = null;
    }

    // 5. PUSHING OBJECTS
    // The CharacterController does not push rigidbodies by itself, so it happens here.
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody body = hit.collider.attachedRigidbody;
        if (body == null || body.isKinematic) return;
        if (hit.moveDirection.y < -0.3f) return;   // we are standing on it, do not push

        Vector3 pushDirection = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);

        // speed = force / mass -> a heavy crate moves slower
        float speed = Mathf.Min(walkSpeed, pushForce / body.mass);
        body.linearVelocity = new Vector3(pushDirection.x * speed, body.linearVelocity.y, pushDirection.z * speed);
    }
}
