using UnityEngine;

// Object can be scaled through 3 size steps: S (0.5x), M (1x), L (2x).
// Mass grows with volume, so with f cubed.
// Used by PRISMA.
[RequireComponent(typeof(Rigidbody))]
public class Scalable : MonoBehaviour
{
    public float baseMass = 5f;                        // mass at size M, kg
    [Range(0, 2)] public int startStep = 1;            // 0 = S, 1 = M, 2 = L
    [Range(0, 2)] public int maxStep = 2;              // largest size this object may reach
    [Range(0, 2)] public int minStep = 0;              // smallest size it may shrink to, however often a beam fires
    public float scaleSpeed = 1.5f;                    // how fast the factor changes, per second

    static readonly float[] factors = { 0.5f, 1f, 2f };
    static readonly string[] stepNames = { "S", "M", "L" };

    public int Step { get; private set; }
    public string StepName => stepNames[Step];

    // What the object will weigh once it finishes growing. Callers that react to
    // mass have to ask for this, because the real mass arrives a moment later.
    public float TargetMass => Mass(Step);

    // What one more grow step would weigh, so a caller can refuse the step before taking it
    // rather than deal with the consequences after.
    public float NextMass => Mass(Mathf.Min(Step + 1, MaxStep));

    float Mass(int step) { float f = factors[step]; return baseMass * f * f * f; }

    float TargetFactor => factors[Step];

    int MaxStep => Mathf.Clamp(maxStep, 0, factors.Length - 1);
    int MinStep => Mathf.Clamp(minStep, 0, MaxStep);

    public bool CanShrink => Step > MinStep;

    const float skin = 0.02f;                          // so resting on the floor is not a collision
    const int attempts = 4;                            // shift-and-retest tries before giving up
    const float maxShift = 0.75f;                      // refuse rather than teleport the object

    Vector3 baseSize;
    Rigidbody body;
    BoxCollider box;
    float factor;                                      // the size the object is at right now

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        box = GetComponent<BoxCollider>();
        baseSize = transform.localScale;   // size in the editor = size M
        factor = 1f;
        Step = Mathf.Clamp(startStep, MinStep, MaxStep);
        Apply(TargetFactor);               // the starting size is set at once, not animated
    }

    void FixedUpdate()
    {
        if (Mathf.Approximately(factor, TargetFactor))
            return;

        Apply(Mathf.MoveTowards(factor, TargetFactor, scaleSpeed * Time.fixedDeltaTime));
    }

    public bool Grow() => Grow(out _);

    // maxStep is an authoring limit, not a physical one: a room where the largest size would
    // strand the object caps it here regardless of where the object happens to be standing.
    // Fits() is the physical limit on top of that: the next size has to actually have room.
    // shift = how far the object had to move to make room, so a caller holding it can follow.
    // false = refused, either because maxStep says no or because nothing nearby fits.
    public bool Grow(out Vector3 shift)
    {
        shift = Vector3.zero;

        int next = Mathf.Min(Step + 1, MaxStep);
        if (next == Step || !Fits(factors[next], out shift))
            return false;

        transform.position += shift;
        Step = next;
        return true;
    }

    public void Shrink() { Step = Mathf.Max(Step - 1, MinStep); }

    public void SetStepInstantly(int step)
    {
        Step = Mathf.Clamp(step, MinStep, MaxStep);
        Apply(TargetFactor);
    }

    // Growing into a wall leaves the object overlapping it, and the solver then either
    // flings it away or wedges it where PRISMA can no longer reach it, which is a dead end
    // for the player. So the box the object is about to occupy is tested first.
    //
    // Rather than refusing outright the moment anything is in the way, every direction the
    // object could slide clear in is tried - left/right, forward/back, up/down - the way a
    // jack shoves itself into place. Only when none of those six directions frees it (the
    // case where it is wedged between two opposite colliders with no slack either way, or
    // boxed in on every side) does it refuse.
    //
    // Apply() keeps the bottom planted, so the centre rises as the object grows: the box
    // has to be tested where it will end up, not where it stands now.
    bool Fits(float next, out Vector3 shift)
    {
        shift = Vector3.zero;
        if (box == null) return true;

        Vector3 scale = baseSize * next;
        // Box.center is ignored here on purpose: the escape math below works on world-axis
        // extents, so the test box has to stay axis aligned too, not follow the object's own
        // rotation (an object that tumbled while held would otherwise make the two disagree).
        Vector3 offset = Vector3.up * (next - factor) * baseSize.y * 0.5f;
        Vector3 halfExtents = Vector3.Scale(box.size, scale) * 0.5f - Vector3.one * skin;
        Vector3 centre = transform.position + offset;

        if (Blocker(centre, halfExtents) == null)
            return true;

        // Six candidate directions: push along one axis at a time and see if that alone
        // clears every blocker. A direction that would have to push through the far wall of
        // whatever it is escaping is rejected rather than followed partway.
        for (int axis = 0; axis < 3; axis++)
        {
            for (int sign = -1; sign <= 1; sign += 2)
            {
                if (TryDirection(centre, halfExtents, axis, sign, out Vector3 found))
                {
                    shift = found;
                    return true;
                }
            }
        }

        shift = Vector3.zero;
        return false;
    }

    // Tries to clear every blocker by moving only along axis, only in the given sign.
    // Fails as soon as a blocker would require moving the other way along this axis -
    // that is the "wedged between two opposite colliders" case.
    bool TryDirection(Vector3 centre, Vector3 halfExtents, int axis, float sign, out Vector3 shift)
    {
        shift = Vector3.zero;

        for (int attempt = 0; attempt < attempts; attempt++)
        {
            Vector3 testCentre = centre + shift;
            Collider blocker = Blocker(testCentre, halfExtents);
            if (blocker == null)
                return true;

            Bounds obstacle = blocker.bounds;
            float gap = halfExtents[axis] + obstacle.extents[axis]
                      - Mathf.Abs(testCentre[axis] - obstacle.center[axis]);

            if (gap <= 0f)
                return false;   // this blocker does not overlap on axis; this direction cannot help

            float side = Mathf.Sign(testCentre[axis] - obstacle.center[axis]);
            if (!Mathf.Approximately(side, sign) && side != 0f)
                return false;   // the blocker is ahead of travel, not behind - would have to push through it

            shift[axis] += sign * (gap + skin);
            if (Mathf.Abs(shift[axis]) > maxShift)
                return false;
        }

        return false;
    }

    // The first collider that the box at this size would not be allowed to overlap.
    Collider Blocker(Vector3 centre, Vector3 halfExtents)
    {
        Collider[] hits = Physics.OverlapBox(centre, halfExtents, Quaternion.identity,
                                             ~0, QueryTriggerInteraction.Ignore);
        foreach (Collider other in hits)
        {
            if (other.transform.IsChildOf(transform)) continue;   // our own colliders
            if (other is CharacterController) continue;            // the player can step aside

            // Dynamic bodies are pushed rather than blocking: that is what makes the jack work.
            if (other.attachedRigidbody != null && !other.attachedRigidbody.isKinematic) continue;

            return other;
        }

        return null;
    }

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
