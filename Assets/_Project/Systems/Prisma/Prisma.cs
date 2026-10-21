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
}
