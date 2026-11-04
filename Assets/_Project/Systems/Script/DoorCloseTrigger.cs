using UnityEngine;
using UnityEngine.Events;

public class DoorCloseTrigger : MonoBehaviour
{
    [SerializeField] bool onlyOnce = true;
    [SerializeField] UnityEvent onPassed;

    bool used;

    void OnTriggerEnter(Collider other)
    {
        if (used || !other.CompareTag("Player"))
            return;

        used = onlyOnce;
        onPassed.Invoke();
    }
}
