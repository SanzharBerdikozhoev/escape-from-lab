using UnityEngine;

// Stand-in for the cryo-block freezer: a resizable object that enters the zone gets frozen.
[RequireComponent(typeof(Collider))]
public class Freezer : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body == null || !body.TryGetComponent(out Scalable _))
            return;

        if (!body.TryGetComponent(out Frost _))
            body.gameObject.AddComponent<Frost>();
    }
}
