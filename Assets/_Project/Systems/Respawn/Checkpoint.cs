using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Checkpoint : MonoBehaviour
{
    [SerializeField] int order;
    [SerializeField] Transform spawnPoint;

    void Reset() => GetComponent<Collider>().isTrigger = true;

    void OnTriggerEnter(Collider other)
    {
        PlayerRespawn respawn = other.GetComponentInParent<PlayerRespawn>();
        if (respawn == null)
            return;

        Transform point = spawnPoint != null ? spawnPoint : transform;
        respawn.SetCheckpoint(order, point);
    }
}
