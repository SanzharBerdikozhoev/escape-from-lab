using UnityEngine;

// Hauptventilator: bläst herunterfallende Würfel Richtung Tisch.
// Physik: Windkraft = windStrength * Leistung * Fläche des Würfels (Seite²).
// Unity teilt die Kraft selbst durch die Masse (a = F / m).
// Ergebnis: M bei 100 % fliegt genauso weit wie S bei 50 %.
// Die Leistung wird NUR vom FanPlateController über SetPower() gesetzt.

public class MainFan : MonoBehaviour
{

    // I hate Header Attribute

    // [Header("Wind")]
    public float windStrength = 100f;      // Kraft pro m² Fläche bei voller Leistung, im Strahlkern

    // [Header("Abschwächung mit Abstand")]
    public float coreLength = 1.5f;

    // [Header("Leistung")]                                         
    public bool alwaysFullPower = false;

    // [Header("Debug")]
    public bool showDebug = true;

    float power = 0f;

    // Andere Skripte können die Leistung lesen, aber nicht ändern.
    public float Power
    {
        get { return power; }
    }

    void Awake()
    {
        if (alwaysFullPower)
            power = 1f;
    }

    // "Leistung setzen".
    // Wird vom FanPlateController aufgerufen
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
                  + ", Abstand = " + GetDistance(rb.position).ToString("0.00") + " m" //GetDistance - distance von Fan
                  + ", Abschwächung = " + GetFalloff(rb.position).ToString("0.00")); //Koeffizient (затухания) Dämpfung in dieser Point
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

        rb.AddForce(-transform.forward * force, ForceMode.Force);
    }

    // Abstand vom Ventilator in Windrichtung 
    // Vector3 point - geben rb.position, point of Cube
    float GetDistance(Vector3 point)
    {
        Vector3 fanPosition = FanOrigin().position; // Fan Positoin
        return Vector3.Dot(point - fanPosition, -transform.forward);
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

    // Fläche, auf die der Wind drückt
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

    // Nur im Editor sichtbar, wenn AirFlow ausgewählt ist
    void OnDrawGizmosSelected()
    {
        Vector3 start = FanOrigin().position;
        Vector3 coreEnd = start + (-transform.forward * coreLength);
        Vector3 farEnd = start + (-transform.forward * coreLength * 4f);

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(start, coreEnd);
        Gizmos.DrawWireSphere(coreEnd, 0.1f);

        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawLine(coreEnd, farEnd);
    }
}