using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using TMPro;

// Steuert das Finale an der Oberfläche:
// Umsehen → Zwischensequenz mit aufsteigender Kamera → Systemmeldung → Abblende → Abspann
public class SurfaceEnding : MonoBehaviour
{
    [Header("Zeitablauf (Sekunden)")]
    [SerializeField] float delayBeforeCutscene = 12f;    // wie lange sich der Spieler frei umsieht
    [SerializeField] float riseDuration = 16f;           // Dauer des Kameraaufstiegs
    [SerializeField] float messageDelayInCutscene = 7f;  // nach wie vielen Sekunden des Aufstiegs die Meldung erscheint
    [SerializeField] float colorLossDuration = 2f;       // wie schnell die Welt ihre Farbe verliert
    [SerializeField] float messageDuration = 4f;         // wie lange die Meldung sichtbar bleibt
    [SerializeField] float fadeDuration = 3f;            // Abblende ins Schwarze
    [SerializeField] float creditsDuration = 8f;         // wie lange der Abspann angezeigt wird

    [Header("Kameras und Spieler")]
    [SerializeField] Transform player;
    [SerializeField] Camera playerCamera;
    [SerializeField] Camera cutsceneCamera;
    [SerializeField] GameObject cutsceneBody;
    [SerializeField] MonoBehaviour playerControl;        // optional

    [Header("Kamerabewegung")]
    [SerializeField] float riseYaw = 17f;                // Blickrichtung um die Hochachse (zum Riesenbaum)
    [SerializeField] float startHeight = 3f;             // Höhe über dem Helden am Anfang
    [SerializeField] float endHeight = 180f;             // Höhe am Ende
    [SerializeField] float endBackDistance = 120f;       // wie weit die Kamera nach hinten fährt
    [SerializeField] float endPitch = 20f;               // Neigung nach unten am Ende (90 = senkrecht nach unten)

    [Header("Oberfläche und Farbe")]
    [SerializeField] TMP_Text systemText;
    [SerializeField] CanvasGroup blackScreen;
    [SerializeField] CanvasGroup credits;
    [SerializeField] Volume breachVolume;                // optional

    [Header("Ton (alles optional)")]
    [SerializeField] AudioSource windSource;
    [SerializeField] AudioSource birdsSource;
    [SerializeField] AudioSource droneSource;
    [SerializeField] AudioSource alertSource;
    [SerializeField] AudioSource musicSource;
    [SerializeField] float birdsFadeTime = 1.5f;         // wie schnell die Vögel verstummen
    [SerializeField] float silenceBeforeMessage = 1f;    // Stille vor der Meldung
    [SerializeField] float droneVolume = 0.6f;
    [SerializeField] float musicVolume = 0.7f;

    [Header("Nach dem Abspann")]
    [SerializeField] string sceneAfterCredits = "";      // leer = im Abspann bleiben

    void Start()
    {
        // Am Anfang ist alles unsichtbar bzw. ausgeschaltet
        systemText.alpha = 0f;
        blackScreen.alpha = 0f;
        credits.alpha = 0f;
        if (breachVolume != null) breachVolume.weight = 0f;
        cutsceneCamera.gameObject.SetActive(false);
        cutsceneBody.SetActive(false);

        StartCoroutine(PlayEnding());
    }

    IEnumerator PlayEnding()
    {
        // 1. Der Spieler sieht sich frei um
        yield return new WaitForSeconds(delayBeforeCutscene);

        // 2. Beginn der Sequenz: Steuerung aus, Körper sichtbar, Kamera wechseln
        if (playerControl != null) playerControl.enabled = false;
        cutsceneBody.SetActive(true);
        playerCamera.enabled = false;
        cutsceneCamera.gameObject.SetActive(true);
        StartCoroutine(CameraRise());                                          // läuft parallel
        StartCoroutine(FadeAudio(droneSource, droneVolume, riseDuration));     // Brummen schwillt während des Aufstiegs an

        // 3. Die Vögel verstummen, danach kurze Stille
        float waitBeforeBirds = Mathf.Max(0f, messageDelayInCutscene - birdsFadeTime - silenceBeforeMessage);
        yield return new WaitForSeconds(waitBeforeBirds);
        yield return FadeAudio(birdsSource, 0f, birdsFadeTime);
        yield return new WaitForSeconds(silenceBeforeMessage);

        // 4. Alarmsignal, Systemmeldung, die Welt verliert ihre Farbe
        if (alertSource != null) alertSource.Play();
        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Clamp01(t + Time.deltaTime / colorLossDuration);
            systemText.alpha = t;
            if (breachVolume != null) breachVolume.weight = t;
            yield return null; // einen Frame warten
        }
        yield return new WaitForSeconds(messageDuration);

        // 5. Abblende: Wind und Brummen verklingen zusammen mit dem Bild
        StartCoroutine(FadeAudio(windSource, 0f, fadeDuration));
        StartCoroutine(FadeAudio(droneSource, 0f, fadeDuration));
        yield return Fade(blackScreen, fadeDuration);

        // 6. Abspann mit Musik
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        StartCoroutine(FadeAudio(musicSource, musicVolume, 3f));
        yield return Fade(credits, 2f);
        yield return new WaitForSeconds(creditsDuration);

        // 7. Optional: nächste Szene laden (z. B. Hauptmenü)
        if (!string.IsNullOrEmpty(sceneAfterCredits))
            SceneManager.LoadScene(sceneAfterCredits);
    }

    IEnumerator CameraRise()
    {
        Transform cam = cutsceneCamera.transform;
        Vector3 center = player.position;

        // Drehung nur um die Hochachse: Richtung, in die die Kamera zurückfährt
        Quaternion yawRotation = Quaternion.Euler(0f, riseYaw, 0f);

        // Start- und Endpunkt relativ zum Helden
        Vector3 startOffset = new Vector3(0f, startHeight, 0f);
        Vector3 endOffset = yawRotation * new Vector3(0f, endHeight, -endBackDistance);

        // Start- und Endrotation der Kamera
        Quaternion startRotation = Quaternion.Euler(90f, riseYaw, 0f);     // senkrecht nach unten
        Quaternion endRotation = Quaternion.Euler(endPitch, riseYaw, 0f);  // fast zum Horizont

        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Clamp01(t + Time.deltaTime / riseDuration);
            float s = Mathf.SmoothStep(0f, 1f, t); // weicher Start und weiches Ende (Easing)

            cam.position = center + Vector3.Lerp(startOffset, endOffset, s);  // lineare Interpolation
            cam.rotation = Quaternion.Slerp(startRotation, endRotation, s);   // sphärische Interpolation
            yield return null;
        }
    }

    // Blendet eine CanvasGroup ein: Alpha von 0 auf 1 in "duration" Sekunden (Alpha-Blending)
    IEnumerator Fade(CanvasGroup group, float duration)
    {
        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Clamp01(t + Time.deltaTime / duration);
            group.alpha = t;
            yield return null;
        }
    }

    // Ändert die Lautstärke einer AudioSource weich auf "targetVolume"
    IEnumerator FadeAudio(AudioSource source, float targetVolume, float duration)
    {
        if (source == null) yield break; // nicht zugewiesen → einfach überspringen

        // Soll der Ton erscheinen, läuft aber noch nicht → mit Lautstärke 0 starten
        if (targetVolume > 0f && !source.isPlaying)
        {
            source.volume = 0f;
            source.Play();
        }

        float startVolume = source.volume;
        float t = 0f;
        while (t < 1f)
        {
            t = Mathf.Clamp01(t + Time.deltaTime / duration);
            source.volume = Mathf.Lerp(startVolume, targetVolume, t);
            yield return null;
        }

        // Ganz verklungen → Wiedergabe stoppen
        if (targetVolume <= 0f) source.Stop();
    }
}