using UnityEngine; // Unity types. Without it the script knows nothing about the camera, the ray or the object.
using UnityEngine.InputSystem; // the new Input System. The keyboard for "E" comes from here.
using TMPro;

public class Interaction : MonoBehaviour // a MonoBehaviour, so it can sit on a GameObject such as the camera
{
    [Header("Aiming")] // attribute, a hint for Unity
    public float range = 2.5f; // metres
    public TMP_Text promptText; // HUD text for "[E] ..." (assigned in the Inspector)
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

    // PROMPT: written into the HUD text every frame
    void LateUpdate()
    {
        if (promptText == null) return;   // no HUD text assigned -> do nothing

        promptText.text = target != null ? "[E] " + target.Hint : "";
    }
}
