using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using TMPro;

// Intro at the start of the game: on a black screen a mission briefing (place, time,
// character, objective) is typed out letter by letter, then the screen fades in.
// Enter or Space skips the intro.
public class IntroSequence : MonoBehaviour
{
    public CanvasGroup blackScreen;     // IntroBlack
    public AudioSource voice;           // Audio Source with the intro voice
    public bool playVoice = false;      // on: the voice plays under the briefing
    public Player player;               // the main Player (movement is off during the intro)
    public ControlsHint controlsHint;   // tutorial hints start after the intro
    public float fadeDuration = 2f;     // seconds for the black screen to fade out

    [Header("Briefing")]
    [FormerlySerializedAs("subtitle")]
    public TMP_Text briefingText;       // the text on the black screen
    public string[] briefing;           // e.g. place, time, character, objective
    public float typeSpeed = 30f;       // letters per second
    public float linePause = 0.4f;      // pause after each line
    public float holdAfter = 2.5f;      // how long the finished briefing stays on screen
    public GameObject skipHint;         // "ENTER TO SKIP"
    public AudioClip[] typeClicks;      // key presses, a random one per typed letter (optional)
    [Range(0f, 1f)] public float typeVolume = 0.5f;

    bool skipped;
    AudioSource typeSource;

    // CryoWakeUp waits for this: the eyes open only after the intro.
    public bool Finished { get; private set; }

    void Start()
    {
        if (typeClicks != null && typeClicks.Length > 0)
        {
            typeSource = gameObject.AddComponent<AudioSource>();   // own source: the clicks must not change the voice's pitch
            typeSource.playOnAwake = false;
            typeSource.spatialBlend = 0f;
        }
        StartCoroutine(PlayIntro());
    }

    void Click(char letter)
    {
        if (typeSource == null || char.IsWhiteSpace(letter))
            return;
        typeSource.pitch = Random.Range(0.95f, 1.05f);   // a little variation, so it does not sound like a metronome
        typeSource.PlayOneShot(typeClicks[Random.Range(0, typeClicks.Length)], typeVolume);
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame))
            skipped = true;
    }

    IEnumerator Wait(float seconds)
    {
        for (float t = 0f; t < seconds && !skipped; t += Time.deltaTime)
            yield return null;
    }

    // Each line is typed out letter by letter under the previous ones.
    IEnumerator TypeBriefing()
    {
        string done = "";
        foreach (string line in briefing)
        {
            for (int i = 1; i <= line.Length && !skipped; i++)
            {
                briefingText.text = done + line.Substring(0, i);
                Click(line[i - 1]);
                yield return Wait(1f / typeSpeed);
            }
            done += line + "\n";
            briefingText.text = done;
            yield return Wait(linePause);
        }
        yield return Wait(holdAfter);
    }

    IEnumerator PlayIntro()
    {
        // 1. Black screen on, player and hints off
        blackScreen.gameObject.SetActive(true);
        blackScreen.alpha = 1f;
        player.enabled = false;
        controlsHint.enabled = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 2. The briefing, until it ends or the player skips
        if (skipHint != null)
            skipHint.SetActive(true);
        if (playVoice && voice != null)
            voice.Play();
        if (briefingText != null && briefing != null)
            yield return TypeBriefing();
        if (voice != null)
            voice.Stop();
        if (briefingText != null)
            briefingText.text = "";
        if (skipHint != null)
            skipHint.SetActive(false);

        // 3. Fade the black screen out
        float fade = 0f;
        while (fade < fadeDuration)
        {
            fade += Time.deltaTime;
            blackScreen.alpha = 1f - fade / fadeDuration;
            yield return null;
        }

        // 4. Intro finished: hide the black screen, give control back
        blackScreen.gameObject.SetActive(false);
        player.enabled = true;
        controlsHint.enabled = true;
        Finished = true;
    }
}
