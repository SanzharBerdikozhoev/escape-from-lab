using UnityEngine;
using UnityEngine.InputSystem;

// Auf ein skalierbares Objekt schauen + Mausrad (oder R / F) = Größe ändern.
// Gehört auf die Main Camera.
public class PrismaPlatzhalter : MonoBehaviour
{
    public float reichweite = 6f;
    public float pauseZwischenSchritten = 0.25f;  // wichtig für Trackpads

    float naechsteZeit;

    void Start()
    {
        Debug.Log("PrismaPlatzhalter läuft auf: " + gameObject.name);
    }

    void Update()
    {
        var maus = Mouse.current;
        var tastatur = Keyboard.current;
        if (maus == null || tastatur == null || Time.time < naechsteZeit) return;

        // Mausrad / Zwei-Finger-Wischen auf dem Trackpad
        float rad = maus.scroll.ReadValue().y;

        // Alternative für Trackpads: R = größer, F = kleiner
        if (tastatur.rKey.wasPressedThisFrame) rad = 1f;
        if (tastatur.fKey.wasPressedThisFrame) rad = -1f;

        if (Mathf.Approximately(rad, 0f)) return;
        naechsteZeit = Time.time + pauseZwischenSchritten;

        // Raycasting: Strahl aus der Kamera nach vorne, p(t) = o + t·d
        Ray strahl = new Ray(transform.position, transform.forward);

        // Trigger (z. B. Sensor der Druckplatte) ignorieren, sonst blockieren sie den Strahl
        if (!Physics.Raycast(strahl, out RaycastHit treffer, reichweite, ~0, QueryTriggerInteraction.Ignore))
        {
            Debug.Log("PRISMA: Strahl trifft nichts (zu weit weg oder ins Leere geschaut)");
            return;
        }

        Skalierbar objekt = treffer.collider.GetComponentInParent<Skalierbar>();
        if (objekt == null)
        {
            Debug.Log($"PRISMA: Strahl trifft '{treffer.collider.name}', das ist nicht skalierbar");
            return;
        }

        if (rad > 0f) objekt.Groesser();
        else objekt.Kleiner();

        Debug.Log($"{objekt.name}: Größe {objekt.StufenName}, Masse {objekt.GetComponent<Rigidbody>().mass:0.##} kg");
    }

    // Fadenkreuz in der Bildschirmmitte, damit man weiß, wohin der Strahl zeigt
    void OnGUI()
    {
        const float groesse = 20f;
        var stil = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 20
        };
        GUI.Label(new Rect(Screen.width / 2f - groesse / 2f, Screen.height / 2f - groesse / 2f, groesse, groesse), "+", stil);
    }
}
