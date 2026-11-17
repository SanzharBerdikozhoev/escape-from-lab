using UnityEngine;

// A fixed beam that grows or shrinks the first Scalable object it touches by one step.
// Belongs on an empty object in front of the emitter mesh; the beam runs along its forward axis.
[RequireComponent(typeof(LineRenderer))]
public class ResizeBeam : MonoBehaviour
{
    public enum Mode { Grow, Shrink, Kill, Dissolve }

    [SerializeField] Mode mode = Mode.Grow;
    [SerializeField] float range = 10f;
    [SerializeField] LayerMask mask = ~0;
    [SerializeField] float thickness = 0f;   // > 0: sweeps a sphere of this radius, so a thrown cube can't slip past the line

    [Header("Colors (match PrismaBeam)")]
    [SerializeField] Color growColor = new Color(0.7f, 1f, 1f);
    [SerializeField] Color shrinkColor = new Color(1f, 0.55f, 0.1f);
    [SerializeField] Color refuseColor = new Color(1f, 0.1f, 0.1f);
    [SerializeField] Color killColor = new Color(1f, 0f, 0f);
    [SerializeField] Color dissolveColor = new Color(0.8f, 0.45f, 1f);

    [Header("Look")]
    [SerializeField] float width = 0.15f;
    [SerializeField] float flashWidth = 0.35f;
    [SerializeField] float flashDuration = 0.3f;

    [Header("Core (optional)")]
    [SerializeField] Renderer core;                // the ball in the emitter; glows in the beam's colour
    [SerializeField] float coreGlow = 2f;          // emission strength of the ball
    [SerializeField] Material coreIdleMaterial;    // optional: the ball while the beam is off (say, plain blue), instead of black

    Material coreLitMaterial;                      // the ball's own material, used while the beam is on

    [SerializeField] bool isActive = true;
    [SerializeField] bool killsPlayer = true;

    [SerializeField] AudioClip resizeSound;

    LineRenderer line;
    Prisma prisma;
    Scalable current;          // what the beam already acted on; untouched again until it leaves
    float length;
    float flashTime;
    Color flashColor;
    MaterialPropertyBlock coreBlock;

    static readonly int baseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int emissionId = Shader.PropertyToID("_EmissionColor");

    Color BeamColor => mode switch
    {
        Mode.Grow => growColor,
        Mode.Shrink => shrinkColor,
        Mode.Dissolve => dissolveColor,
        _ => killColor
    };

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
        line.useWorldSpace = true;
        line.textureMode = LineTextureMode.Tile;   // BeamGlow reads uv.x as metres for its pulses
        length = range;
        if (core != null) coreLitMaterial = core.sharedMaterial;

        if (isActive) Activate();
        else Deactivate();
    }

    void Start()
    {
        prisma = Camera.main.GetComponent<Prisma>();
    }

    void FixedUpdate()
    {
        if (!isActive)
            return;

        Scalable hit = null;
        length = range;

        bool struck = thickness > 0f
            ? Physics.SphereCast(transform.position, thickness, transform.forward, out RaycastHit info, range, mask, QueryTriggerInteraction.Ignore)
            : Physics.Raycast(transform.position, transform.forward, out info, range, mask, QueryTriggerInteraction.Ignore);

        if (struck)
        {
            // A sphere cast reports where the sphere's centre stopped, a thickness short of the surface;
            // draw the line on to the contact point instead.
            length = thickness > 0f ? Vector3.Dot(info.point - transform.position, transform.forward) : info.distance;

            PlayerRespawn respawn = info.collider.GetComponentInParent<PlayerRespawn>();
            if (killsPlayer && respawn != null)
                respawn.Die();

            if (info.rigidbody != null)
                hit = info.rigidbody.GetComponent<Scalable>();
        }

        // Every touch counts here, not just the first: a cube must never get through.
        if (mode == Mode.Dissolve)
        {
            if (hit != null)
                CubeDissolveZone.Dissolve(info.rigidbody);
            return;
        }

        if (hit == current)
            return;

        current = hit;
        if (hit != null)
            Apply(hit);
    }

    public void Activate()
    {
        isActive = true;
        line.enabled = true;
        if (core != null && coreLitMaterial != null)
            core.sharedMaterial = coreLitMaterial;
    }

    public void Deactivate()
    {
        isActive = false;
        current = null;
        line.enabled = false;
        ShowIdleCore();
    }

    // Off: the idle material if there is one (so the emitter still says what it does), black otherwise.
    void ShowIdleCore()
    {
        if (core != null && coreIdleMaterial != null)
        {
            core.sharedMaterial = coreIdleMaterial;
            core.SetPropertyBlock(null);
            return;
        }
        PaintCore(Color.black);
    }

    // Also called by a VentPoint: inside a vent the object's collider is off, so the ray can't see it.
    public bool Apply(Scalable target)
    {
        if (!isActive || mode == Mode.Kill || mode == Mode.Dissolve)
            return false;

        // Comparing steps rather than trusting a return value: Shrink() reports nothing.
        // A frozen object is not touched at all and gets the refuse flash.
        int before = target.Step;
        if (!target.TryGetComponent(out Frost _))
        {
            if (mode == Mode.Grow) target.Grow();
            else target.Shrink();
        }
        bool changed = target.Step != before;

        if (changed && resizeSound != null)
            AudioSource.PlayClipAtPoint(resizeSound, target.transform.position);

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
        if (!isActive)
            return;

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
        PaintCore(color);
    }

    // So switching Mode or isActive in the Inspector updates the emitter without pressing Play.
    void OnValidate()
    {
        if (TryGetComponent(out LineRenderer lineRenderer))
            lineRenderer.enabled = isActive;

        if (isActive || coreIdleMaterial == null)
            PaintCore(isActive ? BeamColor : Color.black);
    }

    // Property block rather than the material: every emitter shares the ball's material.
    void PaintCore(Color color)
    {
        if (core == null) return;

        coreBlock ??= new MaterialPropertyBlock();
        core.GetPropertyBlock(coreBlock);

        Color tint = color;
        Material material = core.sharedMaterial;
        if (material != null && material.HasColor(baseColorId))
            tint.a = material.GetColor(baseColorId).a;   // keep a glass ball see-through

        coreBlock.SetColor(baseColorId, tint);
        coreBlock.SetColor(emissionId, color * coreGlow);
        core.SetPropertyBlock(coreBlock);
    }
}
