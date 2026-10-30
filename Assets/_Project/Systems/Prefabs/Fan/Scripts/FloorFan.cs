using UnityEngine;

// Bodenventilator: schiebt alles, was in die Windzone gelangt, nach vorne.
// Das Skript wird auf das Objekt AirFlow gelegt (das mit dem Box Collider und Is Trigger).
public class FloorFan : MonoBehaviour
{
    // Windstärke. Kann direkt im Inspector geändert werden.
    public float windStrength = 15f;

    // Maximale Objektgröße, die der Ventilator noch wegblasen kann.
    // Alles, was größer ist, wird vom Ventilator ignoriert.
    public float maxObjectSize = 1.5f;

    // Ob in der Console ausgegeben werden soll, wer die Zone betreten hat (zum Testen).
    public bool showDebug = true;

    // Wird EINMAL aufgerufen, wenn ein Objekt die Zone betritt. Nur für Debug-Meldungen.
    void OnTriggerEnter(Collider other)
    {
        if (showDebug && other.attachedRigidbody != null)
        {
            float size = GetObjectSize(other.attachedRigidbody);
            Debug.Log("В зону ветра вошёл: " + other.attachedRigidbody.name + ", размер = " + size);
        }
    }

    // Unity ruft diese Methode ständig auf, solange sich ein Objekt im Trigger befindet.
    // "other" ist der Collider des Objekts, das gerade in der Zone ist.
    void OnTriggerStay(Collider other)
    {
        // Rigidbody dieses Objekts holen (seine "Physik").
        Rigidbody rb = other.attachedRigidbody;

        // Wenn das Objekt keine Physik hat (z. B. Tisch oder Boden), nichts tun.
        if (rb == null)
        {
            return;
        }

        // Zu groß - nicht schieben.
        if (GetObjectSize(rb) > maxObjectSize)
        {
            return;
        }

        // Objekt nach vorne schieben - in Richtung des blauen Pfeils des Ventilators.
        rb.AddForce(transform.forward * windStrength, ForceMode.Acceleration);
    }

    // Eigene Methode: gibt die Größe des Objekts zurück -
    // die größte der drei Seiten seiner Welt-Skalierung.
    float GetObjectSize(Rigidbody rb)
    {
        Vector3 scale = rb.transform.lossyScale;
        return Mathf.Max(scale.x, scale.y, scale.z);
    }
}