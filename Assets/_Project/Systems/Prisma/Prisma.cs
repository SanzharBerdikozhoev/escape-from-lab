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

    [Header("Rotating (held object)")]
    public Key rotateLeftKey = Key.Z;
    public Key rotateRightKey = Key.X;
    public float rotateSpeed = 120f;       // degrees per second around the vertical axis

    [Header("Throwing")]
    public float throwImpulse = 40f;       // strength of the push, kg*m/s
    public float maxThrowSpeed = 15f;      // upper limit

    [Header("Scaling")]
    public float stepCooldown = 0.25f;
    public bool canScale = true;           // off until the module is found; a room can gate it

    float nextScaleTime;
    float rotateInput;                     // -1 left, 0 none, 1 right

    Rigidbody held;                        // null = hands empty
    Collider playerCollider;
    public Rigidbody Held => held;
    public event System.Action<Rigidbody, bool> Scaled;   // body, true = grew, false = shrank
    public event System.Action<Rigidbody> Refused;        // body, or null if aiming at nothing
    public event System.Action<Rigidbody> Released;             
    public event System.Action<Rigidbody> Grabbed; 
    public event System.Action<Rigidbody> Thrown;             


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

        rotateInput = 0f;
        if (keyboard != null && held != null)
        {
            if (keyboard[rotateLeftKey].isPressed) rotateInput -= 1f;
            if (keyboard[rotateRightKey].isPressed) rotateInput += 1f;
        }

        // Size on the wheel, with R and F as a keyboard alternative. stepCooldown keeps one
        // flick of the wheel from spending every step at once.
        float wheel = mouse.scroll.ReadValue().y;

        bool grow = wheel > 0f || (keyboard != null && keyboard.rKey.wasPressedThisFrame);
        bool shrink = wheel < 0f || (keyboard != null && keyboard.fKey.wasPressedThisFrame);

        if ((grow || shrink) && Time.time >= nextScaleTime)
        {
            Scale(grow);
            nextScaleTime = Time.time + stepCooldown;
        }
    }

    void FixedUpdate()
    {
        if (held == null) return;

        Vector3 holdPoint = transform.position + transform.forward * holdDistance;
        Vector3 offset = holdPoint - held.position;

        held.linearVelocity = offset * followStrength;
        // Positive input turns clockwise seen from above, i.e. to the right.
        held.angularVelocity = Vector3.up * (rotateInput * rotateSpeed * Mathf.Deg2Rad);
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
            Refused?.Invoke(body); // too heavy: red flash
            return;
        }

        held = body;
        held.useGravity = false;
        held.interpolation = RigidbodyInterpolation.Interpolate;
        Physics.IgnoreCollision(playerCollider, held.GetComponent<Collider>(), true);
        Grabbed?.Invoke(held);
    }

    void Release()
    {
        Rigidbody body = held; // remember it, Release() sets held to null
        held.useGravity = true;
        Physics.IgnoreCollision(playerCollider, held.GetComponent<Collider>(), false);
        held = null;
        Released?.Invoke(body);
    }

    public void ForceRelease(Rigidbody target)
    {
        if (held == target) Release();
    }

    void Throw()
    {
        Rigidbody body = held;   // remember it, Release() sets held to null
        Release();

        // v = p/m, but capped
        float speed = Mathf.Min(throwImpulse / body.mass, maxThrowSpeed);
        body.linearVelocity = transform.forward * speed;
        Thrown?.Invoke(body);
    }

    // For the cabinet's UnityEvent, once the module is picked up.
    public void EnableScaling() => canScale = true;

    void Scale(bool bigger)
    {
        // Silence here reads as a broken game, so say why nothing happened.
        if (!canScale)
        {
            Debug.Log("PRISMA: scaling module missing");
            return;
        }

        // A held object takes priority, otherwise whatever is being looked at
        Rigidbody body = held != null ? held : TargetBody();
        if (body == null)
        {
            Refused?.Invoke(null);
            return;
        }

        Scalable scalable = body.GetComponent<Scalable>();
        if (scalable == null)
        {
            Refused?.Invoke(body);
            return;
        }

        if (bigger)
        {
            // Growing an object past what PRISMA can carry used to drop it where it stood,
            // and in a tight spot that is where it stayed. Refuse the step while it is in
            // hand: putting it down first is a decision the player makes knowingly.
            if (held == body && scalable.NextMass > maxCarryMass)
            {
                Debug.Log($"PRISMA: {body.name} would be too heavy to hold at the next size");
                Refused?.Invoke(body);
                return;
            }

            if (!scalable.Grow(out _))
            {
                Debug.Log($"PRISMA: {scalable.name} has no room to grow");
                Refused?.Invoke(body);
                return;
            }
        }
        else
        {
            if (!scalable.CanShrink)
            {
                Refused?.Invoke(body);
                return;
            }
            scalable.Shrink();
        }

        Debug.Log($"PRISMA: {scalable.name} -> {scalable.StepName}, {scalable.TargetMass:0.##} kg");
        Scaled?.Invoke(body, bigger);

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
