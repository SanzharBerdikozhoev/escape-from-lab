using UnityEngine; // Unity types. Without it the script knows nothing about the camera, the ray or the object.
using UnityEngine.InputSystem; // the new Input System. The keyboard for "E" comes from here.

public class Interaction : MonoBehaviour // a MonoBehaviour, so it can sit on a GameObject such as the camera
{
    [Header("Aiming")] // attribute, a hint for Unity
    public float range = 2.5f; // metres
    IUsable target;   // what the player is looking at right now (null = nothing usable)

    void Update()
    {
        // Looked up again every frame, so start from "nothing"
        target = null;

        // A ray forward out of the camera
        Ray ray = new Ray(transform.position, transform.forward);

        if(Physics.Raycast(ray, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            // Does the object we hit (or its parent) have IUsable?
            target = hit.collider.GetComponentInParent<IUsable>();
        }

        var keyboard = Keyboard.current;
        if (target != null && keyboard != null && keyboard.eKey.wasPressedThisFrame)
        {
            target.Use();
        }
    }

    // PROMPT: text a little below the centre of the screen
    void OnGUI()
    {
        if (target == null) return;   // nothing usable in view -> draw nothing

        var style = new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = 22
        };

        Rect area = new Rect(0f, Screen.height / 2f + 40f, Screen.width, 40f);
        GUI.Label(area, "[E] " + target.Hint, style);
    }
}

// =====================================================================
// INTERACTION SYSTEM
//
// What it does:
//   The player looks at an object. If it is usable, "[E] <Hint>" appears
//   near the bottom of the screen. Pressing E calls Use() on the object.
//   The ray and the prompt are handled by Interaction.cs, which sits on
//   the Main Camera inside the Player prefab. Nobody needs to touch it.
//
// Making your own object usable:
//   1. Write your own script with ": MonoBehaviour, IUsable"
//   2. Hint = the text for the prompt, e.g. "Oeffnen", "Lesen"
//   3. Use() = what should happen on E
//   4. Drop the script on the object. It needs a normal
//      collider (NOT a trigger), range is 2.5 m.
//
// Example:
//   public class MyDoor : MonoBehaviour, IUsable
//   {
//       public string Hint => "Oeffnen";
//       public void Use() {
//            gameObject.SetActive(false);
//       }
//   }
// =====================================================================
