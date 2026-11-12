using System.Collections.Generic;
using UnityEngine;

public class ReflectingLaser : MonoBehaviour
{
    public float maxDistance = 30f;
    public int maxBounces = 8;
    [SerializeField] bool killsPlayer = true;
    LineRenderer line;
    readonly List<Vector3> points = new List<Vector3>();

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
    }

    void Update()
    {
        Vector3 origin = transform.position;
        Vector3 direction = transform.forward;
        float left = maxDistance;

        points.Clear();
        points.Add(origin);

        for (int i = 0; i <= maxBounces; i++)
        {
            if (!Physics.Raycast(origin, direction, out RaycastHit hit, left, ~0, QueryTriggerInteraction.Ignore))
            {
                points.Add(origin + direction * left);
                break;
            }

            PlayerRespawn respawn = hit.collider.GetComponentInParent<PlayerRespawn>();
            if (killsPlayer && respawn != null)
                respawn.Die();

            points.Add(hit.point);
            left -= hit.distance;

            LaserReceiver receiver = hit.collider.GetComponentInParent<LaserReceiver>();
            if (receiver != null)
                receiver.Hit();

            LaserReflector reflector = hit.collider.GetComponentInParent<LaserReflector>();
            if (reflector == null)
                break;

            Vector3 center = hit.collider.bounds.center;
            points.Add(center);
            direction = reflector.OutDirection;
            origin = center;
        }

        line.positionCount = points.Count;
        line.SetPositions(points.ToArray());
    }
}
