using UnityEngine;
using UnityEngine.InputSystem;

// Prisma: Objekte greifen, werfen & skalieren
// Gehört auf die Main Camera 
public class Prisma : MonoBehaviour
{
    [Header("Zielen")]
    public float reichweite = 4f;

    [Header("Greifen")]
    public float haltAbstand = 2f; // Meter vor der Kamera
    public float folgeStaerke = 15f; // wie stark das Objekt zum Haltepunkt gezogen wird
    public float maxTragMasse = 10f; // schwerer -> nicht greifbar

   [Header("Werfen")]
   public float wurfImpuls = 40f; // Stärke des Stoßes (kg*m/s)
   public float maxWurfTempo = 15f; // Obergrenze

   [Header("Skalieren")]
   public float pauseZwischenSchritten = 0.25f;
   float naechsteSkalierZeit;

    Rigidbody gehalten; // null = Hände leer
    Collider spielerCollider;

    void Start()
    {
        spielerCollider = GetComponentInParent<CharacterController>();
    }

    
    void Update()
    {
        var maus = Mouse.current;
        if (maus==null) return;

        if(maus.leftButton.wasPressedThisFrame) {
            if (gehalten == null) Greifen();
            else LosLassen();
        }
        bool werfen = maus.rightButton.wasPressedThisFrame || (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame);
        if (werfen && gehalten != null) Werfen();

        float rad = maus.scroll.ReadValue().y;
        var tastatur = Keyboard.current;
        if (tastatur != null && tastatur.rKey.wasPressedThisFrame) rad = 1f;
        if (tastatur != null && tastatur.fKey.wasPressedThisFrame) rad = -1f;

        if (!Mathf.Approximately(rad, 0f) && Time.time >= naechsteSkalierZeit) {
            Skalieren(rad > 0f);
            naechsteSkalierZeit = Time.time + pauseZwischenSchritten;
        }
    }

    void FixedUpdate() {
        if (gehalten == null) return;

        Vector3 haltePunkt = transform.position + transform.forward * haltAbstand;
        Vector3 differenz = haltePunkt - gehalten.position;

        gehalten.linearVelocity = differenz * folgeStaerke;
        gehalten.angularVelocity = Vector3.zero;
    }

    Rigidbody ZielObjekt() {
        Ray strahl = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(strahl, out RaycastHit treffer, reichweite, ~0, QueryTriggerInteraction.Ignore))
            return treffer.rigidbody;
        return null;
    }

    void Greifen() {
        Rigidbody rb = ZielObjekt();
        if (rb == null || rb.isKinematic) return;

        if (rb.mass > maxTragMasse) {
            Debug.Log($"PRISMA: {rb.name} ist zu schwer ({rb.mass:0.#} kg)");
            return;
        }
        gehalten = rb;
        gehalten.useGravity = false;
        gehalten.interpolation = RigidbodyInterpolation.Interpolate;
        Physics.IgnoreCollision(spielerCollider, gehalten.GetComponent<Collider>(), true);
    }

    void LosLassen() {
        gehalten.useGravity = true;
        Physics.IgnoreCollision(spielerCollider, gehalten.GetComponent<Collider>(), false);
        gehalten = null;
    }

    void Werfen() {
        Rigidbody rb = gehalten; // merken, denn LosLassen() setzt gehalten auf null
        LosLassen();

        // v = p/m, aber mit Grenze
        float tempo = Mathf.Min(wurfImpuls / rb.mass, maxWurfTempo);
        rb.linearVelocity = transform.forward * tempo;
    }

    void Skalieren(bool groesser) {
        // Gehaltenes Objekt hat Vorrang, sonst das, worauf man schaut
        Rigidbody rb = gehalten != null ? gehalten : ZielObjekt();
        if (rb == null) return;

        Skalierbar objekt = rb.GetComponent<Skalierbar>();
        if (objekt == null) return;

        if (groesser) objekt.Groesser();
        else objekt.Kleiner();

        Debug.Log($"PRISMA: {objekt.name} -> {objekt.StufenName}, {rb.mass:0.##} kg");

        // In der Hand zu schwer geworden -> fallen lassen
        if (gehalten == rb && rb.mass > maxTragMasse) {
            Debug.Log($"PRISMA: {rb.name} ist jetzt zu schwer, losgelassen");
            LosLassen();
        }
    }

    void OnGUI()
      {
        const float groesse = 20f;
        var stil = new GUIStyle(GUI.skin.label) { 
            alignment = TextAnchor.MiddleCenter, fontSize = 20 
        };
        GUI.Label(new Rect(Screen.width / 2f - groesse / 2f, Screen.height / 2f - groesse / 2f, groesse, groesse), "+", stil);
    }
}
