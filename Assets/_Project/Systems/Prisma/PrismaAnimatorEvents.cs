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
        prisma.Scaled += OnScaled;
    }

    void OnDisable()
    {
        prisma.Thrown -= OnThrown;
        prisma.Grabbed -= OnGrabbed;
        prisma.Refused -= OnRefused;
        prisma.Scaled -= OnScaled;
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

    void OnScaled(Rigidbody body, bool grew)
    {
        animator.SetTrigger(grew ? "Grow" : "Shrink");
    }
}
