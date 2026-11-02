using System.Collections;
using UnityEngine;

public class VentilationTube : MonoBehaviour
{
    [Header("Points inside pipe")]
    public Transform[] pathPoints;
    public float travelSpeed = 15f;
    public float alignSpeed = 360f;        // degrees per second while straightening the object out

    [Header("Exit settings")]
    public float exitForce = 5f;
    public Vector3 exitDirection = Vector3.forward;

    private bool isProcessing = false;

    private Prisma playerPrisma;

    void Awake()
    {
        if (pathPoints != null && pathPoints.Length > 1)
            exitDirection = pathPoints[^1].position - pathPoints[^2].position;
    }

    void Start()
    {
        playerPrisma = Camera.main.GetComponent<Prisma>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isProcessing) return;

        Rigidbody rb = other.attachedRigidbody;
        if (rb != null && !rb.isKinematic)
        {
            playerPrisma.ForceRelease(rb);
            StartCoroutine(TransportObject(rb, other));
        }
    }

    IEnumerator TransportObject(Rigidbody rb, Collider col)
    {
        isProcessing = true;

        rb.isKinematic = true;
        col.enabled = false;

        Quaternion upright = Upright(rb.transform.rotation);

        foreach (Transform point in pathPoints)
        {
            if (point == null) continue;

            while (Vector3.Distance(rb.transform.position, point.position) > 0.02f)
            {
                rb.transform.SetPositionAndRotation(
                    Vector3.MoveTowards(rb.transform.position, point.position, travelSpeed * Time.deltaTime),
                    Quaternion.RotateTowards(rb.transform.rotation, upright, alignSpeed * Time.deltaTime));
                yield return null;
            }

            if (point.TryGetComponent(out VentPoint ventPoint) && ventPoint.Process(rb))
            {
                Release(rb, col, upright, ventPoint.DropVelocity);
                yield break;
            }
        }

        Release(rb, col, upright, exitDirection.normalized * exitForce);
    }

    // A cube that leaves on an edge or a corner bounces off whatever it lands on; flat, it settles.
    void Release(Rigidbody rb, Collider col, Quaternion upright, Vector3 velocity)
    {
        rb.transform.rotation = upright;
        col.enabled = true;
        rb.isKinematic = false;
        rb.linearVelocity = velocity;
        rb.angularVelocity = Vector3.zero;
        isProcessing = false;
    }

    // Nearest orientation with every face square to the world axes; for a cube any of them is flat.
    static Quaternion Upright(Quaternion rotation)
    {
        Vector3 e = rotation.eulerAngles;
        return Quaternion.Euler(Mathf.Round(e.x / 90f) * 90f, Mathf.Round(e.y / 90f) * 90f, Mathf.Round(e.z / 90f) * 90f);
    }
}