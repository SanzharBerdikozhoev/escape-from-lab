using UnityEngine;

// Hauptventilator: bläst herunterfallende Würfel Richtung Tisch.
// Physik: Windkraft = windStrength * Leistung * Fläche des Würfels (Seite²).
// Unity teilt die Kraft selbst durch die Masse (a = F / m).
// Ergebnis: M bei 100 % fliegt genauso weit wie S bei 50 %.
// L und Objekte ohne Scalable werden ignoriert.
// Die Leistung wird NUR vom FanPlateController über SetPower() gesetzt.
// Das Skript wird auf das Objekt AirFlow innerhalb von MainFan gelegt.
public class MainFan : MonoBehaviour
{
    [Header("Wind")]
    public float windStrength = 100f;      // Kraft pro m² Fläche bei voller Leistung

    [Header("Debug")]
    public bool showDebug = true;

    // Aktuelle Leistung (0..1). Privat: nicht im Inspector änderbar.
    // Startet mit 0 - Ventilator ist aus, bis der FanPlateController etwas anderes sagt.
    float power = 0f;

    // Andere Skripte können die Leistung lesen, aber nicht ändern.
    public float Power => power;

    // BEFEHL FÜR DAS TEAM: "Leistung setzen".
    // Wird vom FanPlateController aufgerufen: mainFan.SetPower(0.5f);
    public void SetPower(float newPower)
    {
        // Clamp01 hält den Wert im Bereich 0..1.
        power = Mathf.Clamp01(newPower);

        if (showDebug)
        {
            Debug.Log("MainFan: Leistung = " + power);
        }
    }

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
            Debug.Log("MainFan: " + rb.name + " hat kein Scalable - wird ignoriert");
            return;
        }

        Debug.Log("MainFan: " + rb.name + " betritt die Zone, Größe = " + scalable.StepName
                  + ", Masse = " + rb.mass + " kg, Leistung = " + power);
    }

    // Wird ständig aufgerufen, solange sich ein Objekt in der Zone befindet.
    void OnTriggerStay(Collider other)
    {
        // Ventilator ist aus - nichts tun.
        if (power <= 0f)
        {
            return;
        }

        Rigidbody rb = other.attachedRigidbody;
        if (rb == null)
        {
            return;
        }

        // Nur Prisma-Würfel (mit Scalable).
        Scalable scalable = rb.GetComponent<Scalable>();
        if (scalable == null)
        {
            return;
        }

        // L wird ignoriert.
        if (scalable.Step == 2)
        {
            return;
        }

        // Windkraft hängt von Leistung und Fläche ab.
        float force = windStrength * power * GetArea(rb);

        // ForceMode.Force: Unity teilt durch die Masse.
        rb.AddForce(transform.forward * force, ForceMode.Force);
    }

    // Fläche, auf die der Wind drückt: Seite * Seite.
    float GetArea(Rigidbody rb)
    {
        Vector3 scale = rb.transform.lossyScale;
        float side = Mathf.Max(scale.x, scale.y, scale.z);
        return side * side;
    }
}