using UnityEngine;

public class FairyAnimation : MonoBehaviour
{
    [SerializeField] Animator animator;
    CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        Vector3 velocity = controller.velocity;
        velocity.y = 0; // ignore vertical movement
        animator.SetFloat("Speed", velocity.magnitude); // set the speed parameter based on horizontal movement
        
    }
}
