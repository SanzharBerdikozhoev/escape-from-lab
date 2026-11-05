using UnityEngine;

public class PrismaAnimatorEvents : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] Prisma prisma;

    void OnEnable()
    {
        prisma.Thrown += OnThrown;
    }

    void OnDisable()
    {
        prisma.Thrown -= OnThrown;
    }

    void OnThrown(Rigidbody body)
    {
        animator.SetTrigger("Throw");
    }
}
