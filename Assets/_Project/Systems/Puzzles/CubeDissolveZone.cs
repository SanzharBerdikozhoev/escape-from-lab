using UnityEngine;

// Takes cubes out of play: a spawned cube is destroyed and its spawner drops a new one,
// any other cube goes back to where it was at the last checkpoint. A player falling in dies,
// so a pit with this at the bottom is never a dead end.
[RequireComponent(typeof(Collider))]
public class CubeDissolveZone : MonoBehaviour
{
    [SerializeField] bool killsPlayer = true;

    void Reset() => GetComponent<Collider>().isTrigger = true;

    void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body != null && body.GetComponent<Scalable>() != null)
        {
            Dissolve(body);
            return;
        }

        PlayerRespawn respawn = other.GetComponentInParent<PlayerRespawn>();
        if (killsPlayer && respawn != null)
            respawn.Die();
    }

    // Shared with the dissolve beam.
    public static void Dissolve(Rigidbody body)
    {
        // A cube vanishing out of PRISMA's grip would leave it holding nothing.
        Prisma prisma = Camera.main != null ? Camera.main.GetComponent<Prisma>() : null;
        if (prisma != null)
            prisma.ForceRelease(body);

        if (body.TryGetComponent(out SpawnedCube spawned))
        {
            spawned.Dissolve();
            return;
        }

        if (body.TryGetComponent(out RespawnReset reset))
            reset.Restore();
    }
}
