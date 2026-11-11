using UnityEngine;

public class FairyAnimation : MonoBehaviour
{
    [SerializeField] Animator animator;
    Vector3 lastPosition;

    void Start()
    {
        lastPosition = transform.position;
    }

    void LateUpdate()
    {
        Vector3 velocity = transform.position - lastPosition;
        velocity.y = 0; // ignore vertical movement
        animator.SetFloat("Speed", velocity.magnitude / Time.deltaTime, 0.1f, Time.deltaTime); 
        lastPosition = transform.position;
    }
}
