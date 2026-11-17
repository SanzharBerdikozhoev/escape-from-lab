using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

public class PlateSensor : MonoBehaviour
{
    [SerializeField] float minMass = 3f;
    [SerializeField] PlateButton button;
    [SerializeField] TMP_Text massLabel;
    [SerializeField] UnityEvent onPressed;
    [SerializeField] UnityEvent onReleased;

    // Colliders rather than bodies: one that is switched off or deactivated (a VentilationTube does that
    // to whatever it carries away) never gets an OnTriggerExit, so it has to be dropped by hand.
    readonly HashSet<Collider> touching = new HashSet<Collider>();
    readonly HashSet<Rigidbody> bodies = new HashSet<Rigidbody>();

    bool isPressed;
    Prisma prisma;

    void Awake() => UpdateMassLabel();

    void OnValidate() => UpdateMassLabel();

    void UpdateMassLabel()
    {
        if (massLabel != null)
            massLabel.text = "≥<space=0.15em>" + minMass.ToString("0.##", CultureInfo.InvariantCulture) + "<size=60%> kg</size>";
    }

    void Start()
    {
        prisma = Camera.main.GetComponent<Prisma>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody != null)
            touching.Add(other);
    }

    void OnTriggerExit(Collider other) => touching.Remove(other);

    void Update()
    {
        touching.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);

        // A body with several colliders on the plate still counts once.
        bodies.Clear();
        foreach (Collider c in touching)
            if (c.attachedRigidbody != null)
                bodies.Add(c.attachedRigidbody);

        float mass = 0f;
        foreach (Rigidbody body in bodies)
        {
            // Prisma carries the weight of what it holds, so the plate doesn't feel it.
            if (prisma != null && body == prisma.Held)
                continue;
            mass += body.mass;
        }

        bool pressed = mass >= minMass;
        if (pressed == isPressed)
            return;

        isPressed = pressed;

        // A second sensor on the same plate (another threshold) has no button of its own.
        if (isPressed)
        {
            if (button != null) button.Press();
            onPressed.Invoke();
        }
        else
        {
            if (button != null) button.Release();
            onReleased.Invoke();
        }
    }
}
