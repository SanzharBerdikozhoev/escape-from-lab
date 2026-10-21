using UnityEngine;
using UnityEngine.InputSystem;

// Einfacher First-Person-Controller (Entwurf, Ebene -4)
// Gehen (WASD), Umsehen (Maus), Springen (Leertaste), Kollision über CharacterController
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Bewegung")]
    public float gehGeschwindigkeit = 4f;      // Meter pro Sekunde
    public float sprungHoehe = 1.2f;           // Meter
    public float gravitation = -9.81f;         // m/s²

    [Header("Maus")]
    public Transform kamera;                   // Main Camera (Kind des Players)
    public float mausEmpfindlichkeit = 0.1f;   // Grad pro Pixel

    [Header("Schieben")]
    public float schubKraft = 10f;             // schwere Objekte bewegen sich langsamer

    CharacterController controller;
    float vertikaleGeschwindigkeit;            // Geschwindigkeit nach oben/unten
    float kameraNeigung;                       // Rotation der Kamera um die X-Achse

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;  // Maus in der Mitte festhalten
        Cursor.visible = false;
    }

    void Update()
    {
        var tastatur = Keyboard.current;
        var maus = Mouse.current;
        if (tastatur == null || maus == null) return;

        // 1. UMSEHEN (Rotation)
        Vector2 mausDelta = maus.delta.ReadValue() * mausEmpfindlichkeit;

        // Links/rechts: der ganze Körper dreht sich um die Y-Achse
        transform.Rotate(0f, mausDelta.x, 0f);

        // Hoch/runter: nur die Kamera neigt sich um die X-Achse (begrenzt auf ±85°)
        kameraNeigung -= mausDelta.y;
        kameraNeigung = Mathf.Clamp(kameraNeigung, -85f, 85f);
        kamera.localRotation = Quaternion.Euler(kameraNeigung, 0f, 0f);

        // 2. RICHTUNG (Vektoren)
        float x = 0f, z = 0f;
        if (tastatur.wKey.isPressed) z += 1f;
        if (tastatur.sKey.isPressed) z -= 1f;
        if (tastatur.dKey.isPressed) x += 1f;
        if (tastatur.aKey.isPressed) x -= 1f;

        // Lokale Achsen des Spielers in Weltkoordinaten kombinieren
        Vector3 richtung = transform.right * x + transform.forward * z;

        // Diagonal sonst schneller (Länge √2 statt 1) → normieren
        if (richtung.sqrMagnitude > 1f) richtung.Normalize();

        // 3. SCHWERKRAFT UND SPRINGEN
        if (controller.isGrounded && vertikaleGeschwindigkeit < 0f)
            vertikaleGeschwindigkeit = -2f;    // leicht auf den Boden drücken

        if (controller.isGrounded && tastatur.spaceKey.wasPressedThisFrame)
            vertikaleGeschwindigkeit = Mathf.Sqrt(sprungHoehe * -2f * gravitation); // v = √(2gh)

        vertikaleGeschwindigkeit += gravitation * Time.deltaTime;  // v = v + g·Δt

        // 4. BEWEGEN (mit Kollision)
        Vector3 bewegung = richtung * gehGeschwindigkeit + Vector3.up * vertikaleGeschwindigkeit;
        controller.Move(bewegung * Time.deltaTime);

        // Escape: Maus wieder freigeben
        if (tastatur.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    // 5. OBJEKTE SCHIEBEN
    // Der CharacterController schiebt Rigidbodies nicht von selbst, deshalb hier.
    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Rigidbody rb = hit.collider.attachedRigidbody;
        if (rb == null || rb.isKinematic) return;
        if (hit.moveDirection.y < -0.3f) return;   // wir stehen darauf, nicht schieben

        Vector3 schubRichtung = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);

        // Geschwindigkeit = Kraft / Masse → schwere Kiste bewegt sich langsamer
        float tempo = Mathf.Min(gehGeschwindigkeit, schubKraft / rb.mass);
        rb.linearVelocity = new Vector3(schubRichtung.x * tempo, rb.linearVelocity.y, schubRichtung.z * tempo);
    }
}
