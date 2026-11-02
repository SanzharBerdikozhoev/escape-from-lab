using System.Collections;
using UnityEngine;

public class VentilationTube : MonoBehaviour
{
    [Header("Points inside pipe")]
    public Transform[] pathPoints;
    public float travelSpeed = 15f;

    [Header("Exit settings")]
    public float exitForce = 5f;
    public Vector3 exitDirection = Vector3.forward;

    private bool isProcessing = false;

    private Prisma playerPrisma;

    void Awake()
    {
        if (pathPoints != null || pathPoints.Length > 1)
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

        foreach (Transform point in pathPoints)
        {
            if (point == null) continue;

            while (Vector3.Distance(rb.transform.position, point.position) > 0.02f)
            {
                rb.transform.position = Vector3.MoveTowards(rb.transform.position, point.position, travelSpeed * Time.deltaTime);
                yield return null;
            }
        }

        col.enabled = true;
        rb.isKinematic = false;

        rb.linearVelocity = exitDirection.normalized * exitForce;

        isProcessing = false;
    }
}