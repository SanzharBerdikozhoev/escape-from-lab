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
    [SerializeField] AudioSource droneSource;
    [SerializeField] AudioSource alertSource;
    [SerializeField] AudioSource musicSource;
    [SerializeField] float droneVolume = 0.6f;
    [SerializeField] float musicVolume = 0.7f;

    [Header("Nach dem Abspann")]
    [SerializeField] string sceneAfterCredits = "";      // leer = im Abspann bleiben


    // ───────────────────── Start ─────────────────────

    void Start()
    {
        Debug.Log("SurfaceEnding: Start");
        HideEverything();
        StartCoroutine(PlayEnding());
    }

    // Der gesamte Ablauf des Finales – Schritt für Schritt
    IEnumerator PlayEnding()
    {
        yield return new WaitForSeconds(delayBeforeCutscene);    // 1. Spieler sieht sich um
        StartCutscene();                                         // 2. Kamera wechseln, Aufstieg beginnt
        yield return new WaitForSeconds(messageDelayInCutscene); // 3. Kamera steigt, Warten auf die Meldung
        yield return ShowSystemMessage();                        // 4. Meldung + Farbverlust
        yield return new WaitForSeconds(messageDuration);
        yield return FadeToBlack();                              // 5. Abblende
        yield return ShowCredits();                              // 6. Abspann mit Musik
        LoadNextScene();                                         // 7. optional: nächste Szene
    }


    // ───────────────────── Schritte ─────────────────────

    // Am Anfang ist alles unsichtbar bzw. ausgeschaltet
    void HideEverything()
    {
        systemText.alpha = 0f;
        blackScreen.alpha = 0f;
        credits.alpha = 0f;
        if (breachVolume != null) breachVolume.weight = 0f;
        cutsceneCamera.gameObject.SetActive(false);
        cutsceneBody.SetActive(false);
    }

    // Steuerung aus, Körper sichtbar, Kamera wechseln, Aufstieg und Brummen starten
    void StartCutscene()
    {
        Debug.Log("SurfaceEnding: Cutscene beginnt");
        if (playerControl != null) playerControl.enabled = false;
        cutsceneBody.SetActive(true);
        playerCamera.enabled = false;
        cutsceneCamera.gameObject.SetActive(true);

        StartCoroutine(CameraRise());                                      // läuft parallel
        StartCoroutine(FadeAudio(droneSource, droneVolume, riseDuration)); // Brummen schwillt an
    }

    // Alarmsignal, Text erscheint, die Welt verliert gleichzeitig ihre Farbe
    IEnumerator ShowSystemMessage()
    {
        if (alertSource != null) alertSource.Play();

        float t = 0f;
        while (t < 1f)
        {
            t = Progress(t, colorLossDuration);
            systemText.alpha = t;
            if (breachVolume != null) breachVolume.weight = t;
            yield return null; // einen Frame warten
        }
    }

    // Wind und Brummen verklingen, das Bild wird schwarz
    IEnumerator FadeToBlack()
    {
        StartCoroutine(FadeAudio(windSource, 0f, fadeDuration));
        StartCoroutine(FadeAudio(droneSource, 0f, fadeDuration));
        yield return Fade(blackScreen, fadeDuration);
    }

    // Mauszeiger frei, Musik und Abspann einblenden
    IEnumerator ShowCredits()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        StartCoroutine(FadeAudio(musicSource, musicVolume, 3f));
        yield return Fade(credits, 2f);
        yield return new WaitForSeconds(creditsDuration);
    }

    // Nächste Szene laden, falls eine angegeben ist
    void LoadNextScene()
    {
        if (sceneAfterCredits != "")
            SceneManager.LoadScene(sceneAfterCredits);
    }


    // ───────────────────── Kamera ─────────────────────

    // Kamera fliegt vom Kopf des Helden nach oben und neigt sich zum Horizont
    IEnumerator CameraRise()
    {
        Transform cam = cutsceneCamera.transform;
        Vector3 center = player.position;

        Vector3 startPosition = center + new Vector3(0f, startHeight, 0f);
        Vector3 endPosition = center + EndOffset();

        float startPitch = 90f; // senkrecht nach unten

        float t = 0f;
        while (t < 1f)
        {
            t = Progress(t, riseDuration);
            float s = Mathf.SmoothStep(0f, 1f, t); // weicher Start und weiches Ende (Easing)

            // Position: lineare Interpolation zwischen Start- und Endpunkt
            cam.position = Vector3.Lerp(startPosition, endPosition, s);

            // Rotation: nur die Neigung ändert sich, die Richtung bleibt gleich
            float pitch = Mathf.Lerp(startPitch, endPitch, s);
            cam.eulerAngles = new Vector3(pitch, riseYaw, 0f);

            yield return null;
        }
    }

    // Endpunkt der Kamera relativ zum Helden:
    // endHeight nach oben und endBackDistance nach hinten, in Richtung riseYaw
    Vector3 EndOffset()
    {
        float angle = riseYaw * Mathf.Deg2Rad;              // Grad → Radiant

        float x = -Mathf.Sin(angle) * endBackDistance;      // nach hinten, seitlicher Anteil
        float z = -Mathf.Cos(angle) * endBackDistance;      // nach hinten, Anteil nach vorne/hinten

        return new Vector3(x, endHeight, z);
    }


    // ───────────────────── Hilfsfunktionen ─────────────────────

    // Erhöht t pro Frame so, dass es nach "duration" Sekunden genau 1 erreicht
    float Progress(float t, float duration)
    {
        return Mathf.Clamp01(t + Time.deltaTime / duration);
    }

    // Blendet eine CanvasGroup ein: Alpha von 0 auf 1 (Alpha-Blending)
    IEnumerator Fade(CanvasGroup group, float duration)
    {
        float t = 0f;
        while (t < 1f)
        {
            t = Progress(t, duration);
            group.alpha = t;
            yield return null;
        }
    }

    // Ändert die Lautstärke einer AudioSource weich auf "targetVolume"
    IEnumerator FadeAudio(AudioSource source, float targetVolume, float duration)
    {
        if (source == null) yield break; // nicht zugewiesen → überspringen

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
            t = Progress(t, duration);
            source.volume = Mathf.Lerp(startVolume, targetVolume, t);
            yield return null;
        }

        if (targetVolume <= 0f) source.Stop(); // ganz verklungen → stoppen
    }
}