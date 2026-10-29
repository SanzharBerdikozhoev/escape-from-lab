using UnityEngine;

// Object can be scaled through 3 size steps: S (0.5x), M (1x), L (2x).
// Mass grows with volume, so with f cubed.
// Used by PRISMA.
[RequireComponent(typeof(Rigidbody))]
public class Scalable : MonoBehaviour
{
    public float baseMass = 5f;                        // mass at size M, kg
    [Range(0, 2)] public int startStep = 1;            // 0 = S, 1 = M, 2 = L
    public float scaleSpeed = 1.5f;                    // how fast the factor changes, per second

    static readonly float[] factors = { 0.5f, 1f, 2f };
    static readonly string[] stepNames = { "S", "M", "L" };

    public int Step { get; private set; }
    public string StepName => stepNames[Step];

    // What the object will weigh once it finishes growing. Callers that react to
    // mass have to ask for this, because the real mass arrives a moment later.
    public float TargetMass => baseMass * TargetFactor * TargetFactor * TargetFactor;

    float TargetFactor => factors[Step];

    Vector3 baseSize;
    Rigidbody body;
    float factor;                                      // the size the object is at right now

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        baseSize = transform.localScale;   // size in the editor = size M
        factor = 1f;
        Step = Mathf.Clamp(startStep, 0, factors.Length - 1);
        Apply(TargetFactor);               // the starting size is set at once, not animated
    }

    void FixedUpdate()
    {
        if (Mathf.Approximately(factor, TargetFactor))
            return;

        Apply(Mathf.MoveTowards(factor, TargetFactor, scaleSpeed * Time.fixedDeltaTime));
    }

    public void Grow() { Step = Mathf.Min(Step + 1, factors.Length - 1); }
    public void Shrink() { Step = Mathf.Max(Step - 1, 0); }

    // Growing over several physics steps instead of in one assignment is what lets the
    // object push what is around it, so a crate can be used as a jack.
    void Apply(float next)
    {
        float previous = factor;
        factor = next;

        // Scaling matrix: all three axes by the same factor
        transform.localScale = baseSize * factor;

        // Scaling happens around the centre, so the bottom would lift away as the object
        // grows. Move the centre by half the height change to keep the bottom planted.
        transform.position += Vector3.up * (factor - previous) * baseSize.y * 0.5f;

        // mass ~ volume ~ f cubed (determinant of the scaling matrix)
        body.mass = baseMass * factor * factor * factor;
        body.WakeUp();
    }
}
