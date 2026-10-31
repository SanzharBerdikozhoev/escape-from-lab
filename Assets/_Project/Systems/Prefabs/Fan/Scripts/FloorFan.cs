using System.Collections.Generic;
using UnityEngine;

// Bodenventilator: reagiert auf die Größe des Würfels (Scalable.Step).
// S (0) - wird stark bis zum Ende geschoben.
// M (1) - wird kurz angeschoben, danach wackelt er nur.
// L (2) - bewegt sich nicht, wackelt nur.
// Objekte ohne Scalable (Spieler, Türen usw.) werden ignoriert.
// Das Skript wird auf das Objekt AirFlow gelegt (Box Collider mit Is Trigger).
public class FloorFan : MonoBehaviour
{
    [Header("Wind")]
    public float smallStrength = 15f;      // Schubkraft für S
    public float mediumStrength = 18f;      // Schubkraft für M (nur am Anfang)
    public float mediumPushTime = 0.5f;    // wie lange M geschoben wird, in Sekunden

    [Header("Wackeln")]
    public float mediumWobble = 35f;       // Wackelstärke für M
    public float largeWobble = 0f;         // Wackelstärke für L
    public float wobbleSpeed = 6f;         // Wackelgeschwindigkeit

    [Header("Debug")]
    public bool showDebug = true;

    // Tabelle: Würfel -> Zeitpunkt, an dem er die Zone betreten hat.
    Dictionary<Rigidbody, float> enterTimes = new Dictionary<Rigidbody, float>();

    // Wird EINMAL aufgerufen, wenn ein Objekt die Zone betritt.
    void OnTriggerEnter(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null)
        {
            return;
        }

        // Eintrittszeit merken.
        enterTimes[rb] = Time.time;

        if (showDebug)
        {
            Scalable scalable = rb.GetComponent<Scalable>();
            string size = scalable != null ? scalable.StepName : "kein Scalable - wird ignoriert";
            Debug.Log("FloorFan: " + rb.name + " betritt die Zone, Größe = " + size);
        }
    }

    // Wird EINMAL aufgerufen, wenn ein Objekt die Zone verlässt.
    void OnTriggerExit(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb != null)
        {
            // Eintrag aus der Tabelle entfernen.
            enterTimes.Remove(rb);
        }
    }

    // Wird ständig aufgerufen, solange sich ein Objekt in der Zone befindet.
    void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.attachedRigidbody;
        if (rb == null)
        {
            return;
        }

        // Nur Objekte mit Scalable (Prisma-Würfel) werden beeinflusst.
        Scalable scalable = rb.GetComponent<Scalable>();
        if (scalable == null)
        {
            return;
        }

        if (scalable.Step == 0)
        {
            // S: stark schieben, solange er in der Zone ist.
            Push(rb, smallStrength);
        }
        else if (scalable.Step == 1)
        {
            // M: am Anfang kurz schieben, danach nur wackeln.
            float timeInZone = Time.time - GetEnterTime(rb);

            if (timeInZone < mediumPushTime)
            {
                Push(rb, mediumStrength);
            }
            else
            {
                Wobble(rb, mediumWobble);
            }
        }
        else
        {
            // L: nur wackeln.
            Wobble(rb, largeWobble);
        }
    }

    // In Windrichtung schieben (blauer Pfeil).
    void Push(Rigidbody rb, float strength)
    {
        rb.AddForce(transform.forward * strength, ForceMode.Acceleration);
    }

    // Hin und her kippen um die Achse quer zum Wind.
    // Mathf.Sin wechselt gleichmäßig zwischen +1 und -1.
    void Wobble(Rigidbody rb, float strength)
    {
        float wave = Mathf.Sin(Time.time * wobbleSpeed);
        rb.AddTorque(transform.right * wave * strength, ForceMode.Acceleration);
    }

    // Eintrittszeit aus der Tabelle holen.
    // Falls kein Eintrag existiert, jetzt einen anlegen.
    float GetEnterTime(Rigidbody rb)
    {
        if (!enterTimes.TryGetValue(rb, out float time))
        {
            time = Time.time;
            enterTimes[rb] = time;
        }
        return time;
    }
}