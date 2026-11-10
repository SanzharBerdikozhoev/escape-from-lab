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
            bodies.Add(other.attachedRigidbody);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.attachedRigidbody != null)
            bodies.Remove(other.attachedRigidbody);
    }

    void Update()
    {
        bodies.RemoveWhere(body => body == null);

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

        if (isPressed)
        {
            button.Press();
            onPressed.Invoke();
        }
        else
        {
            button.Release();
            onReleased.Invoke();
        }
    }
}
