using UnityEngine;
using UnityEngine.InputSystem;

// A pop-up card in the style of the tutorial card. Show() opens it; while it is open the
// player, PRISMA and [E] are off (the world keeps running). Any key or mouse button closes it.
// Lives on the HUD; the card itself is a copy of the tutorial card.
public class InfoCard : MonoBehaviour
{
    [SerializeField] GameObject card;          // hidden until Show()
    [SerializeField] Player player;            // movement and looking are off while the card is open
    [SerializeField] float ignoreInput = 0.4f; // seconds; the press that opened the card must not close it

    Behaviour[] paused;
    float openedAt;

    void Awake() => card.SetActive(false);

    public void Show()
    {
        if (card.activeSelf)
            return;

        card.SetActive(true);
        openedAt = Time.unscaledTime;

        // everything that reads the player's input
        Camera view = Camera.main;
        paused = new Behaviour[]
        {
            player,
            view != null ? view.GetComponent<Prisma>() : null,
            view != null ? view.GetComponent<Interaction>() : null,
        };
        foreach (Behaviour b in paused)
            if (b != null)
                b.enabled = false;

        // with Interaction off its prompt would stay frozen on screen
        var interaction = paused[2] as Interaction;
        if (interaction != null && interaction.promptText != null)
            interaction.promptText.text = "";
    }

    void Update()
    {
        if (!card.activeSelf || Time.unscaledTime - openedAt < ignoreInput)
            return;

        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        bool pressed = (keyboard != null && keyboard.anyKey.wasPressedThisFrame)
            || (mouse != null && (mouse.leftButton.wasPressedThisFrame || mouse.rightButton.wasPressedThisFrame));
        if (pressed)
            Close();
    }

    void Close()
    {
        card.SetActive(false);
        foreach (Behaviour b in paused)
            if (b != null)
                b.enabled = true;
    }
}
