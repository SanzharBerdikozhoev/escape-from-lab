using UnityEngine;

// Spielt Schrittgeräusche, wenn der Spieler auf dem Boden läuft.
// Gehört auf das Player-Objekt (neben CharacterController und Player).
// Player.cs wird NICHT verändert.
[RequireComponent(typeof(AudioSource))]
public class Schritte : MonoBehaviour
{
    [Header("Sounds")]
    public AudioClip[] schrittSounds;                 // mehrere Varianten
    [Range(0f, 1f)] public float lautstaerke = 0.6f;

    [Header("Takt")]
    public float abstandZwischenSchritten = 0.5f;     // Sekunden zwischen zwei Schritten
    public float mindestTempo = 0.5f;                 // m/s, langsamer = kein Schritt

    CharacterController controller;
    Player spieler;
    AudioSource quelle;
    float timer;
    int letzterIndex = -1;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        spieler = GetComponent<Player>();
        quelle = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (schrittSounds == null || schrittSounds.Length == 0) return;

        // Wie schnell bewegt sich der Spieler wirklich? (nur waagerecht)
        Vector3 v = controller.velocity;
        float tempo = new Vector3(v.x, 0f, v.z).magnitude;

        bool aufLeiter = spieler != null && spieler.Ladder != null;
        bool laeuft = controller.isGrounded && !aufLeiter && tempo > mindestTempo;

        if (!laeuft)
        {
            // Stehen / Luft / Leiter: Timer "voll" machen,
            // damit beim Loslaufen der erste Schritt sofort kommt
            timer = abstandZwischenSchritten;
            return;
        }

        timer += Time.deltaTime;
        if (timer >= abstandZwischenSchritten)
        {
            timer = 0f;
            SpieleSchritt();
        }
    }

    void SpieleSchritt()
    {
        // Zufälliger Sound, aber nicht zweimal hintereinander derselbe
        int i = Random.Range(0, schrittSounds.Length);
        if (schrittSounds.Length > 1 && i == letzterIndex)
            i = (i + 1) % schrittSounds.Length;
        letzterIndex = i;

        // Tonhöhe leicht variieren -> klingt natürlicher
        quelle.pitch = Random.Range(0.9f, 1.1f);
        quelle.PlayOneShot(schrittSounds[i], lautstaerke);
    }
}