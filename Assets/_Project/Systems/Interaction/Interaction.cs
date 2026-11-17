using UnityEngine; 
using UnityEngine.InputSystem; 
using TMPro;

public class Interaction : MonoBehaviour 
{
    [Header("Aiming")] 
    public float range = 2.5f;
    public TMP_Text promptText; 
    IUsable target;   

    void Update()
    {
        target = null;

        Ray ray = new Ray(transform.position, transform.forward);

        if(Physics.Raycast(ray, out RaycastHit hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            target = hit.collider.GetComponentInParent<IUsable>();
        }

        var keyboard = Keyboard.current;
        if (target != null && keyboard != null && keyboard.eKey.wasPressedThisFrame)
        {
            target.Use();
        }
    }

    void LateUpdate()
    {
        if (promptText == null) return;  

        promptText.text = target != null ? "[E] " + target.Hint : "";
    }
}
