using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Intro at the start of the game: black screen + voice, then fade in.
// Enter skips the intro.
public class IntroSequence : MonoBehaviour
{
    public CanvasGroup blackScreen;     // IntroBlack
    public AudioSource voice;           // Audio Source with the intro voice
    public Player player;               // the main Player (movement is off during the intro)
    public ControlsHint controlsHint;   // tutorial hints start after the intro
    public float fadeDuration = 2f;     // seconds for the black screen to fade out

    bool skipped;

    // CryoWakeUp waits for this: the eyes open only after the intro.
    public bool Finished { get; private set; }

    void Start()
    {
        StartCoroutine(PlayIntro());
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard != null && keyboard.enterKey.wasPressedThisFrame)
            skipped = true;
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

        // 2. Play the voice and wait until it ends (or Enter is pressed)
        voice.Play();
        float time = 0f;
        while (time < voice.clip.length && !skipped)
        {
            time += Time.deltaTime;
            yield return null;   // wait one frame
        }
        voice.Stop();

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