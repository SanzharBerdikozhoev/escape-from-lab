using UnityEngine;
using UnityEngine.InputSystem;

// Prisma: grab, throw and scale objects.
// Belongs on the Main Camera.
public class Prisma : MonoBehaviour
{
    [Header("Aiming")]
    public float range = 4f;

    [Header("Grabbing")]
    public float holdDistance = 2f;        // metres in front of the camera
    public float followStrength = 15f;     // how hard the object is pulled to the hold point
    public float maxCarryMass = 10f;       // heavier -> cannot be grabbed

    [Header("Throwing")]
    public float throwImpulse = 40f;       // strength of the push, kg*m/s
    public float maxThrowSpeed = 15f;      // upper limit

    [Header("Scaling")]
    public float stepCooldown = 0.25f;

    float nextScaleTime;

    Rigidbody held;                        // null = hands empty
    Collider playerCollider;

    void Start()
    {
        playerCollider = GetComponentInParent<CharacterController>();
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;

        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (held == null) Grab();
            else Release();
        }

        var keyboard = Keyboard.current;

        bool throwPressed = mouse.rightButton.wasPressedThisFrame
            || (keyboard != null && keyboard.pKey.wasPressedThisFrame);
        if (throwPressed && held != null) Throw();

        float wheel = mouse.scroll.ReadValue().y;
        if (keyboard != null && keyboard.rKey.wasPressedThisFrame) wheel = 1f;
        if (keyboard != null && keyboard.fKey.wasPressedThisFrame) wheel = -1f;

        if (!Mathf.Approximately(wheel, 0f) && Time.time >= nextScaleTime)
        {
            Scale(wheel > 0f);
            nextScaleTime = Time.time + stepCooldown;
        }
    }

    void FixedUpdate()
    {
        if (held == null) return;

        Vector3 holdPoint = transform.position + transform.forward * holdDistance;
        Vector3 offset = holdPoint - held.position;

        held.linearVelocity = offset * followStrength;
        held.angularVelocity = Vector3.zero;
    }

    Rigidbody TargetBody()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
            return hit.rigidbody;
        return null;
    }

    void Grab()
    {
        Rigidbody body = TargetBody();
        if (body == null || body.isKinematic) return;

        if (body.mass > maxCarryMass)
        {
            Debug.Log($"PRISMA: {body.name} is too heavy ({body.mass:0.#} kg)");
            return;
        }

        held = body;
        held.useGravity = false;
        held.interpolation = RigidbodyInterpolation.Interpolate;
        Physics.IgnoreCollision(playerCollider, held.GetComponent<Collider>(), true);
    }

    void Release()
    {
        held.useGravity = true;
        Physics.IgnoreCollision(playerCollider, held.GetComponent<Collider>(), false);
        held = null;
    }

    void Throw()
    {
        Rigidbody body = held;   // remember it, Release() sets held to null
        Release();

        // v = p/m, but capped
        float speed = Mathf.Min(throwImpulse / body.mass, maxThrowSpeed);
        body.linearVelocity = transform.forward * speed;
    }

    void Scale(bool bigger)
    {
        // A held object takes priority, otherwise whatever is being looked at
        Rigidbody body = held != null ? held : TargetBody();
        if (body == null) return;

        Scalable scalable = body.GetComponent<Scalable>();
        if (scalable == null) return;

        if (bigger) scalable.Grow();
        else scalable.Shrink();

        Debug.Log($"PRISMA: {scalable.name} -> {scalable.StepName}, {scalable.TargetMass:0.##} kg");

        // Became too heavy while in hand -> drop it (can be potentially removed due to lack of necessity)
        if (held == body && scalable.TargetMass > maxCarryMass)
        {
            Debug.Log($"PRISMA: {body.name} is now too heavy, released");
            Release();
        }
    }

    void OnGUI()
    {
        const float size = 20f;
        var style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 20
        };
        GUI.Label(new Rect(Screen.width / 2f - size / 2f, Screen.height / 2f - size / 2f, size, size), "+", style);
    }
}
