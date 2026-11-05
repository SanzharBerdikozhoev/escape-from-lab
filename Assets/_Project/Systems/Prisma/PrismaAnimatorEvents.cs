using UnityEngine;

public class PrismaAnimatorEvents : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Prisma prisma;

    void OnEnable()
    {
        prisma.Thrown += OnThrown;
        prisma.Grabbed += OnGrabbed;
        prisma.Refused += OnRefused;
    }

    void OnDisable()
    {
        prisma.Thrown -= OnThrown;
        prisma.Grabbed -= OnGrabbed;
        prisma.Refused -= OnRefused;
    }

    void OnThrown(Rigidbody body)
    {
        animator.SetTrigger("Throw");
    }

    void OnGrabbed(Rigidbody body)
    {
        animator.SetTrigger("Grab");
    }

    void OnRefused(Rigidbody body)
    {
        animator.SetTrigger("Refuse");
    }
}
