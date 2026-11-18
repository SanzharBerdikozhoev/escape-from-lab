using UnityEngine;
using TMPro;

// Mouse prompts for PRISMA, under the [E] prompt of Interaction.
// Not an IUsable: that one is always "[E] ...", while PRISMA runs on the mouse and what it can do
// depends on its state. Reads the same conditions as Prisma, so any body it can grab gets a prompt.
// Belongs on the Main Camera, next to Prisma.
[RequireComponent(typeof(Prisma))]
public class PrismaPrompt : MonoBehaviour
{
    // mouse icons from the MouseIcons sprite asset; tint=1 draws them in the prompt's colour
    const string lmb = "<sprite name=\"lmb\" tint=1>";
    const string rmb = "<sprite name=\"rmb\" tint=1>";
    const string wheel = "<sprite name=\"wheel\" tint=1>";
    const string grab = lmb + " Take";
    const string drop = lmb + " Place    " + rmb + " Shot";
    const string resize = wheel + " Resize";

    Prisma prisma;
    string text;

    public TMP_Text promptText;                    // HUD text for PRISMA prompts (assigned in the Inspector)
    [SerializeField] TMP_SpriteAsset mouseIcons;   // left button, right button, wheel

    void Awake()
    {
        prisma = GetComponent<Prisma>();
        if (promptText != null && mouseIcons != null)
            promptText.spriteAsset = mouseIcons;
    }

    void Update()
    {
        Rigidbody held = prisma.Held;
        Rigidbody body = held != null ? held : Target();
        text = null;

        if (body == null || body.isKinematic)
            return;

        if (held != null)
            text = drop;
        else if (body.mass <= prisma.maxCarryMass)
            text = grab;

        if (prisma.canScale && body.GetComponent<Scalable>() != null)
            text = text == null ? resize : text + "    " + resize;
    }

    Rigidbody Target()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, prisma.range, ~0, QueryTriggerInteraction.Ignore))
            return hit.rigidbody;
        return null;
    }

    void LateUpdate()
    {
        if (promptText == null) return;

        promptText.text = text ?? "";
    }
}
