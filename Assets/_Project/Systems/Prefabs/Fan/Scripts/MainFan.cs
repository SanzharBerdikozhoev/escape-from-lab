using UnityEngine;

// Hauptventilator: bläst herunterfallende kleine Würfel in Richtung Tisch.
// Die Stärke hängt von der Leistung ab (0 - aus, 0.5 - halbe, 1 - volle Leistung).
// Das Skript wird auf das Objekt AirFlow innerhalb von MainFan gelegt.
public class MainFan : MonoBehaviour
{
    // Windstärke bei voller Leistung.
    public float windStrength = 20f;

    // Aktuelle Leistung. [Range] macht im Inspector einen Schieberegler von 0 bis 1 daraus.
    [Range(0f, 1f)]
    public float power = 1f;

    // Maximale Objektgröße, die der Ventilator wegblasen kann.
    public float maxObjectSize = 1.2f;

    // Ob Meldungen in der Console ausgegeben werden sollen.
    public bool showDebug = true;

    // BEFEHL FÜR DAS TEAM: "Leistung setzen".
    // Das Platten-Skript ruft ihn so auf: mainFan.SetPower(0.5f);
    public void SetPower(float newPower)
    {
        // Clamp01 hält den Wert im Bereich 0..1 (z. B. falls versehentlich 5 übergeben wird).
        power = Mathf.Clamp01(newPower);

        if (showDebug)
        {
            Debug.Log("Главный вентилятор: мощность = " + power);
        }
    }

    public void IncreasePower()
    {
        power = Mathf.Clamp01(power + 0.5f);
    }

    public void DecreasePower()
    {
        power = Mathf.Clamp01(power - 0.5f);
    }

    // Wird EINMAL aufgerufen, wenn ein Objekt die Zone betritt. Nur für Debug-Meldungen.
    void OnTriggerEnter(Collider other)
    {
        if (showDebug && other.attachedRigidbody != null)
        {
            Debug.Log("Главный вентилятор: в зону вошёл " + other.attachedRigidbody.name
                      + ", размер = " + GetObjectSize(other.attachedRigidbody)
                      + ", мощность = " + power);
        }
    }

    // Wird ständig aufgerufen, solange sich ein Objekt in der Zone befindet.
    void OnTriggerStay(Collider other)
    {
        // Ventilator ist aus - nichts tun.
        if (power <= 0f)
        {
            return;
        }

        // Rigidbody des Objekts holen (seine "Physik").
        Rigidbody rb = other.attachedRigidbody;

        // Keine Physik - nichts zu schieben.
        if (rb == null)
        {
            return;
        }

        // Zu groß - nicht schieben.
        if (GetObjectSize(rb) > maxObjectSize)
        {
            return;
        }

        // Endgültige Kraft = Windstärke * Leistung.
        rb.AddForce(transform.forward * windStrength * power, ForceMode.Acceleration);
    }

    // Eigene Methode: gibt die Größe des Objekts zurück -
    // die größte der drei Seiten seiner Welt-Skalierung.
    float GetObjectSize(Rigidbody rb)
    {
        Vector3 scale = rb.transform.lossyScale;
        return Mathf.Max(scale.x, scale.y, scale.z);
    }
}