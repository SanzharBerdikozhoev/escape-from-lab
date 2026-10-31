using UnityEngine;

// Bodenventilator: läuft immer mit voller Leistung.
// Physik: Windkraft = windStrength * Fläche des Würfels (Seite²).
// Unity teilt die Kraft selbst durch die Masse (a = F / m).
// Dadurch wird M langsamer geschoben als S (doppelt so groß, aber achtmal so schwer).
// L wird nicht geschoben, sondern wackelt nur.
// Objekte ohne Scalable (Spieler usw.) werden ignoriert.
// Das Skript wird auf das Objekt AirFlow gelegt (Box Collider mit Is Trigger).
public class FloorFan : MonoBehaviour
{
    [Header("Wind")]
    public float windStrength = 50f;       // Kraft pro m² Fläche

    [Header("Wackeln (nur L)")]
    public float largeWobble = 18f;        // Wackelstärke für L
    public float wobbleSpeed = 6f;         // Wackelgeschwindigkeit

    [Header("Debug")]
    public bool showDebug = true;

    // Wird EINMAL aufgerufen, wenn ein Objekt die Zone betritt. Nur für Debug-Meldungen.
    void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (!showDebug || rb == null)
        {
            return;
        }

        Scalable scalable = rb.GetComponent<Scalable>();
        if (scalable == null)
        {
            Debug.Log("FloorFan: " + rb.name + " hat kein Scalable - wird ignoriert");
            return;
        }

        Debug.Log("FloorFan: " + rb.name + " betritt die Zone, Größe = " + scalable.StepName
                  + ", Masse = " + rb.mass + " kg, Fläche = " + GetArea(rb) + " m²");
    }

    // Wird ständig aufgerufen, solange sich ein Objekt in der Zone befindet.
    void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null)
        {
            return;
        }

        // Nur Prisma-Würfel (mit Scalable) werden beeinflusst.
        Scalable scalable = rb.GetComponent<Scalable>();
        if (scalable == null)
        {
            return;
        }

        // L: nicht schieben, nur wackeln.
        if (scalable.Step == 2)
        {
            Wobble(rb);
            return;
        }

        // S und M: Windkraft hängt von der Fläche ab.
        float force = windStrength * GetArea(rb);

        // ForceMode.Force: Unity teilt durch die Masse -> schwere Würfel beschleunigen langsamer.
        rb.AddForce(transform.forward * force, ForceMode.Force);
    }

    // Hin und her kippen um die Achse quer zum Wind.
    void Wobble(Rigidbody rb)
    {
        float wave = Mathf.Sin(Time.time * wobbleSpeed);
        rb.AddTorque(transform.right * wave * largeWobble, ForceMode.Acceleration);
    }

    // Fläche, auf die der Wind drückt: Seite * Seite.
    // Seite = größte Achse der aktuellen Welt-Skalierung (beim Wachsen ändert sie sich mit).
    float GetArea(Rigidbody rb)
    {
        Vector3 scale = rb.transform.lossyScale;
        float side = Mathf.Max(scale.x, scale.y, scale.z);
        return side * side;
    }
}