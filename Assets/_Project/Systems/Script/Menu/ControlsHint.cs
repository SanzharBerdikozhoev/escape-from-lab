using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

// Tutorial card at the start of the game.
// Each hint stays until the player performs the action.
public class ControlsHint : MonoBehaviour
{
    [Header("Tutorial card")]
    public GameObject panel;            // TutorialPanel
    public TMP_Text stepLabel;          // "TUTORIAL 1/4"
    public TMP_Text titleText;          // "UMSEHEN"
    public TMP_Text descriptionText;    // explanation line
    public GameObject[] icons;          // MouseIcon, WASDIcon, SpaceIcon, EIcon (same order as the hints)

    public float minShowTime = 1.5f;    // each hint is visible at least this long (seconds)

    string[] titles =
    {
        "UMSEHEN",
        "BEWEGEN",
        "SPRINGEN",
        "INTERAGIEREN"
    };

    string[] descriptions =
    {
        "Bewege die Maus, um dich umzusehen",
        "Benutze W, A, S, D zum Laufen",
        "Drücke die Leertaste zum Springen",
        "Drücke E, um Objekte zu benutzen"
    };

    int step = 0;      // which hint is shown right now
    float shownTime;   // how long the current hint has been visible

    void Start()
    {
        ShowStep();
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        shownTime += Time.deltaTime;

        // Has the player done what the current hint asks?
        bool done = false;
        switch (step)
        {
            case 0: // look around
                done = mouse.delta.ReadValue().sqrMagnitude > 25f;
                break;
            case 1: // walk
                done = keyboard.wKey.isPressed || keyboard.aKey.isPressed
                    || keyboard.sKey.isPressed || keyboard.dKey.isPressed;
                break;
            case 2: // jump
                done = keyboard.spaceKey.wasPressedThisFrame;
                break;
            case 3: // use
                done = keyboard.eKey.wasPressedThisFrame;
                break;
        }

        // Next hint only if the action is done AND the hint was visible long enough
        if (done && shownTime >= minShowTime)
        {
            step++;
            ShowStep();
        }
    }

    void ShowStep()
    {
        shownTime = 0f;

        // All hints done -> hide the card and switch this script off
        if (step >= titles.Length)
        {
            panel.SetActive(false);
            enabled = false;
            return;
        }

        stepLabel.text = "TUTORIAL " + (step + 1) + "/" + titles.Length;
        titleText.text = titles[step];
        descriptionText.text = descriptions[step];

        // Only the icon with the same number as the hint is visible
        for (int i = 0; i < icons.Length; i++)
        {
            icons[i].SetActive(i == step);
        }
    }
}