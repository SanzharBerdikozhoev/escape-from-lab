using UnityEngine;

// A fixed beam that grows or shrinks the first Scalable object it touches by one step.
// Belongs on an empty object in front of the emitter mesh; the beam runs along its forward axis.
[RequireComponent(typeof(LineRenderer))]
public class ResizeBeam : MonoBehaviour
{
    public enum Mode { Grow, Shrink }

    [SerializeField] Mode mode = Mode.Grow;
    [SerializeField] float range = 10f;
    [SerializeField] LayerMask mask = ~0;

    [Header("Colors (match PrismaBeam)")]
    [SerializeField] Color growColor = new Color(0.7f, 1f, 1f);
    [SerializeField] Color shrinkColor = new Color(1f, 0.55f, 0.1f);
    [SerializeField] Color refuseColor = new Color(1f, 0.1f, 0.1f);

    [Header("Look")]
    [SerializeField] float width = 0.04f;
    [SerializeField] float flashWidth = 0.12f;
    [SerializeField] float flashDuration = 0.3f;

    LineRenderer line;
    Prisma prisma;
    Scalable current;          // what the beam already acted on; untouched again until it leaves
    float length;
    float flashTime;
    Color flashColor;

    Color BeamColor => mode == Mode.Grow ? growColor : shrinkColor;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = true;
        length = range;
    }

    void Start()
    {
        prisma = Camera.main.GetComponent<Prisma>();
    }

    void FixedUpdate()
    {
        Scalable hit = null;
        length = range;

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit info, range, mask, QueryTriggerInteraction.Ignore))
        {
            length = info.distance;
            if (info.rigidbody != null)
                hit = info.rigidbody.GetComponent<Scalable>();
        }

        if (hit == current)
            return;

        current = hit;
        if (hit != null)
            Apply(hit);
    }

    // Also called by a VentPoint: inside a vent the object's collider is off, so the ray can't see it.
    public bool Apply(Scalable target)
    {
        // Comparing steps rather than trusting a return value: Shrink() reports nothing.
        // A frozen object is not touched at all and gets the refuse flash.
        int before = target.Step;
        if (!target.TryGetComponent(out Frost _))
        {
            if (mode == Mode.Grow) target.Grow();
            else target.Shrink();
        }
        bool changed = target.Step != before;

        Flash(changed ? BeamColor : refuseColor);

        // L must stay too heavy to carry; the beam may not hand the player one.
        Rigidbody body = target.GetComponent<Rigidbody>();
        if (changed && prisma != null && prisma.Held == body && target.TargetMass > prisma.maxCarryMass)
            prisma.ForceRelease(body);

        return changed;
    }

    void Flash(Color color)
    {
        flashTime = flashDuration;
        flashColor = color;
    }

    void LateUpdate()
    {
        flashTime = Mathf.Max(flashTime - Time.deltaTime, 0f);
        float k = flashTime / flashDuration;
        float punch = k * k;

        Vector3 start = transform.position;
        line.SetPosition(0, start);
        line.SetPosition(1, start + transform.forward * length);

        Color color = Color.Lerp(BeamColor, flashColor, punch);
        line.startColor = color;
        line.endColor = color;
        line.widthMultiplier = Mathf.Lerp(width, flashWidth, punch);
    }
}
