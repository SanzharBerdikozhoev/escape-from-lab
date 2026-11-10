using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class OpenCapsuleDoor : MonoBehaviour, IUsable
{
    float openAngle = 105f;

    float speed = 2f;

    bool isOpen = false;

    float progress = 0;

    Quaternion closedRotation;
    Quaternion openedRotation;

    [SerializeField] UnityEvent opened;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        closedRotation = transform.localRotation;
        openedRotation = closedRotation * Quaternion.Euler(0, openAngle, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (isOpen)
        {
            progress += speed * Time.deltaTime;
            transform.localRotation = Quaternion.Slerp(closedRotation, openedRotation,
            Mathf.Clamp01(progress));
        }

    }
    string IUsable.Hint => !isOpen ? "Open capsule" : "";

    void IUsable.Use()
    {
        if (isOpen) return;
        isOpen = true;
        opened.Invoke();
    }
}
