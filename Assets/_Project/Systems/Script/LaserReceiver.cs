using UnityEngine;
using UnityEngine.Events;

public class LaserReceiver : MonoBehaviour
{
    [SerializeField] float releaseDelay = 0.1f; 
    [SerializeField] Renderer lamp;               
    [SerializeField] Material offMaterial;
    [SerializeField] Material onMaterial;
    [SerializeField] UnityEvent onPressed;
    [SerializeField] UnityEvent onReleased;

    float lastHitTime = -10f;
    bool isPressed;

    public void Hit() => lastHitTime = Time.time;

    void Start() => UpdateLamp();

    void Update()
    {
        bool pressed = Time.time - lastHitTime <= releaseDelay;
        if (pressed == isPressed)
            return;

        isPressed = pressed;
        UpdateLamp();

        if (isPressed)
            onPressed.Invoke();
        else
            onReleased.Invoke();
    }

    void UpdateLamp()
    {
        if (lamp != null && offMaterial != null && onMaterial != null)
            lamp.sharedMaterial = isPressed ? onMaterial : offMaterial;
    }
}