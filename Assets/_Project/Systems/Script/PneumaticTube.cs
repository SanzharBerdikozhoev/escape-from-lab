using System.Collections;
using UnityEngine;

public class PneumaticTube : MonoBehaviour
{
    public Transform[] path;          // points along the pipe: slot → bends → exit
    public float speed = 6f;          // meters per second inside the pipe
    public float maxSize = 0.6f;      // only objects smaller than this fit in
    public float exitPush = 2f;       // push when the object comes out

    BoxCollider zone;
    bool busy;

    void Awake()
    {
        zone = GetComponent<BoxCollider>();
        zone.isTrigger = true;
    }

    // Every physics step: is a small loose object inside the slot right now?
    void FixedUpdate()
    {
        if (busy || path == null || path.Length == 0)
            return;

        Vector3 center = transform.TransformPoint(zone.center);
        Vector3 half = Vector3.Scale(zone.size, transform.lossyScale) * 0.5f;
        foreach (Collider c in Physics.OverlapBox(center, half, transform.rotation, ~0, QueryTriggerInteraction.Ignore))
        {
            Rigidbody rb = c.attachedRigidbody;
            if (rb == null || rb.isKinematic)
                continue;                                   // static, held or already in the tube

            Vector3 size = c.bounds.size;
            if (Mathf.Max(size.x, size.y, size.z) > maxSize)
                continue;                                   // too big for the tube

            StartCoroutine(Send(rb, c));
            break;
        }
    }

    IEnumerator Send(Rigidbody rb, Collider col)
    {
        busy = true;

        // The tube moves it now, not physics.
        CollisionDetectionMode oldMode = rb.collisionDetectionMode;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;
        col.enabled = false;                                // don't hit the pipe walls

        foreach (Transform point in path)
        {
            while (Vector3.Distance(rb.transform.position, point.position) > 0.01f)
            {
                rb.transform.position = Vector3.MoveTowards(rb.transform.position, point.position, speed * Time.deltaTime);
                yield return null;
            }
        }

        // Out of the exit: physics again, with a little push along the last piece of pipe.
        col.enabled = true;
        rb.isKinematic = false;
        rb.collisionDetectionMode = oldMode;
        Transform last = path[path.Length - 1];
        Vector3 dir = path.Length > 1 ? (last.position - path[path.Length - 2].position).normalized : Vector3.down;
        rb.linearVelocity = dir * exitPush;

        // Wait a moment so the object leaves the exit before the tube takes the next one.
        yield return new WaitForSeconds(0.3f);
        busy = false;
    }

    // Shows the route in the Scene view.
    void OnDrawGizmos()
    {
        if (path == null || path.Length == 0)
            return;
        Gizmos.color = Color.cyan;
        Vector3 previous = transform.position;
        foreach (Transform point in path)
        {
            if (point == null) continue;
            Gizmos.DrawLine(previous, point.position);
            Gizmos.DrawWireSphere(point.position, 0.08f);
            previous = point.position;
        }
    }

}
