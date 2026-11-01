using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class PrismaBeam : MonoBehaviour
{
    [SerializeField] Prisma prisma;

    [Header("Colors")]
    [SerializeField] Color holdColor = new Color(0.25f, 0.88f, 1f);    // cyan
    [SerializeField] Color growColor = new Color(0.7f, 1f, 1f);        // bright cyan-white
    [SerializeField] Color shrinkColor = new Color(1f, 0.55f, 0.1f);   // orange
    [SerializeField] Color refuseColor = new Color(1f, 0.1f, 0.1f);    // red

    [Header("Flash")]
    [SerializeField] float flashDuration = 0.3f;    // seconds
    [SerializeField] float baseWidth = 0.02f;
    [SerializeField] float flashWidth = 0.07f;

    LineRenderer line;
    float flashTime;            // seconds left of the current flash, 0 = no flash
    Color flashColor;
    Transform flashTarget;      // what the flash points at, null = straight ahead

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = 2;
    }

    // Subscribe while active, unsubscribe when switched off
    void OnEnable()
    {
        prisma.Scaled += OnScaled;
        prisma.Refused += OnRefused;
    }

    void OnDisable()
    {
        prisma.Scaled -= OnScaled;
        prisma.Refused -= OnRefused;
    }

    void OnScaled(Rigidbody body, bool grew) => Flash(body, grew ? growColor : shrinkColor);

    void OnRefused(Rigidbody body) => Flash(body, refuseColor);

    void Flash(Rigidbody body, Color color)
    {
        flashTime = flashDuration;
        flashColor = color;
        flashTarget = body != null ? body.transform : null;
    }

    void LateUpdate()
    {
        Rigidbody held = prisma.Held;

        flashTime = Mathf.Max(flashTime - Time.deltaTime, 0f);
        float k = flashTime / flashDuration;   // 1 = flash just started, 0 = over
        float punch = k * k;                   // ease-out: bright at once, fades fast, then slowly

        line.enabled = held != null || k > 0f;
        if (!line.enabled) return;

        // Where the beam ends
        Vector3 start = transform.position;
        Vector3 end;
        if (held != null) end = held.transform.position;
        else if (flashTarget != null) end = flashTarget.position;
        else end = start + prisma.transform.forward * prisma.range;   // shot into nothing

        line.SetPosition(0, start);
        line.SetPosition(1, end);

        // Color: holding = cyan with a short tint, free flash = fades out completely
        Color color;
        if (held != null)
        {
            color = Color.Lerp(holdColor, flashColor, punch);
        }
        else
        {
            color = flashColor;
            color.a = punch;                   // additive: alpha 0 = invisible
        }
        line.startColor = color;
        line.endColor = color;

        line.widthMultiplier = Mathf.Lerp(baseWidth, flashWidth, punch);
    }
}