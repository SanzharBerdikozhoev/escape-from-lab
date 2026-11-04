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
    public float windStrength = 100f;      // Kraft pro m² Fläche bei voller Leistung, im Strahlkern

    [Header("Abschwächung mit Abstand")]
    public float coreLength = 1.5f;        // Länge des Strahlkerns in Metern (volle Kraft)

    [Header("Debug")]
    public bool showDebug = true;

    // Aktuelle Leistung (0..1). Privat: nicht im Inspector änderbar.
    [SerializeField] public float power = 0f;

    // Andere Skripte können die Leistung lesen, aber nicht ändern.
    public float Power => power;

    // BEFEHL FÜR DAS TEAM: "Leistung setzen".
    // Wird vom FanPlateController aufgerufen: mainFan.SetPower(0.5f);
    public void SetPower(float newPower)
    {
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
                  + ", Leistung = " + power
                  + ", Abstand = " + GetDistance(rb.position).ToString("0.00") + " m"
                  + ", Abschwächung = " + GetFalloff(rb.position).ToString("0.00"));
    }

    // Wird ständig aufgerufen, solange sich ein Objekt in der Zone befindet.
    void OnTriggerStay(Collider other)
    {
        if (power <= 0f)
        {
            return;
        }

        Rigidbody rb = other.attachedRigidbody;
        if (rb == null)
        {
            return;
        }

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

        // Windkraft hängt von Leistung, Fläche und Abstand ab.
        float force = windStrength * power * GetArea(rb) * GetFalloff(rb.position);

        rb.AddForce(transform.forward * force, ForceMode.Force);
    }

    // Abstand vom Ventilator in Windrichtung (wie ein Maßband entlang des blauen Pfeils).
    float GetDistance(Vector3 point)
    {
        Vector3 fanPosition = FanOrigin().position;
        return Vector3.Dot(point - fanPosition, transform.forward);
    }

    // Abschwächung: 1 im Strahlkern, danach (coreLength / Abstand)².
    float GetFalloff(Vector3 point)
    {
        float distance = GetDistance(point);

        if (distance <= coreLength)
        {
            return 1f;
        }

        float ratio = coreLength / distance;
        return ratio * ratio;
    }

    // Fläche, auf die der Wind drückt: Seite * Seite.
    float GetArea(Rigidbody rb)
    {
        Vector3 scale = rb.transform.lossyScale;
        float side = Mathf.Max(scale.x, scale.y, scale.z);
        return side * side;
    }

    // Der Ventilator selbst = Elternobjekt MainFan. Falls keins da ist, AirFlow selbst.
    Transform FanOrigin()
    {
        return transform.parent != null ? transform.parent : transform;
    }

    // Nur im Editor sichtbar, wenn AirFlow ausgewählt ist:
    // gelb = Strahlkern (volle Kraft), orange = Bereich, in dem der Wind schwächer wird.
    void OnDrawGizmosSelected()
    {
        Vector3 start = FanOrigin().position;
        Vector3 coreEnd = start + transform.forward * coreLength;
        Vector3 farEnd = start + transform.forward * coreLength * 4f;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(start, coreEnd);
        Gizmos.DrawWireSphere(coreEnd, 0.1f);

        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawLine(coreEnd, farEnd);
    }
}