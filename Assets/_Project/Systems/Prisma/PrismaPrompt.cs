using UnityEngine;

// Mouse prompts for PRISMA, under the [E] prompt of Interaction.
// Not an IUsable: that one is always "[E] ...", while PRISMA runs on the mouse and what it can do
// depends on its state. Reads the same conditions as Prisma, so any body it can grab gets a prompt.
// Belongs on the Main Camera, next to Prisma.
[RequireComponent(typeof(Prisma))]
public class PrismaPrompt : MonoBehaviour
{
    const string grab = "[LButton] Take";
    const string drop = "[LButton] Place    [RButton] Shot";
    const string resize = "[Mouse Wheel] Resize";

    Prisma prisma;
    string text;

    void Awake()
    {
        prisma = GetComponent<Prisma>();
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

    void OnGUI()
    {
        if (text == null) return;

        var style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 22
        };

        Rect area = new Rect(0f, Screen.height / 2f + 80f, Screen.width, 40f);
        GUI.Label(area, text, style);
    }
}
