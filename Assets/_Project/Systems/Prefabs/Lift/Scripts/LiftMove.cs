using UnityEngine;

public class LiftMove : MonoBehaviour
{
    [Header("Lift")]
    public float height = 15.5f;
    public float speed = 1f;
    public bool startOnPlay = false;  // true = the lift starts by itself when the game starts

    [Header("Cab doors (children of the lift)")]
    public Transform doorLeft;
    public Transform doorRight;
    public Vector3 slideDirection = Vector3.right;
    public float openDistance = 1.2f;
    public float doorSpeed = 1.5f;

    Rigidbody body;
    Vector3 bottom, top;
    bool goUp;
    bool arrived;
    CharacterController rider;
    Vector3 leftClosed, rightClosed;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;   
        bottom = transform.position;
        top = bottom + Vector3.up * height;
        goUp = startOnPlay;

        // The player can spawn already inside the cab (after a scene change).
        // Then the doors must start closed instead of visibly closing on the first frames.
        rider = FindRiderInside();
        if (rider != null)
            goUp = true;

        if (goUp)
        {
            leftClosed = doorLeft != null ? doorLeft.localPosition : Vector3.zero;
            rightClosed = doorRight != null ? doorRight.localPosition : Vector3.zero;
            return;
        }

        Vector3 offset = slideDirection.normalized * openDistance;
        if (doorLeft != null)
        {
            leftClosed = doorLeft.localPosition;
            doorLeft.localPosition = leftClosed - offset;
        }
        if (doorRight != null)
        {
            rightClosed = doorRight.localPosition;
            doorRight.localPosition = rightClosed + offset;
        }
    }

    void Update()
    {
        bool wantOpen = !goUp || arrived;

        Vector3 offset = wantOpen ? slideDirection.normalized * openDistance : Vector3.zero;
        if (doorLeft != null)
            doorLeft.localPosition = Vector3.MoveTowards(doorLeft.localPosition, leftClosed - offset, doorSpeed * Time.deltaTime);
        if (doorRight != null)
            doorRight.localPosition = Vector3.MoveTowards(doorRight.localPosition, rightClosed + offset, doorSpeed * Time.deltaTime);

        bool doorsClosed = (doorLeft == null || doorLeft.localPosition == leftClosed)
                        && (doorRight == null || doorRight.localPosition == rightClosed);

        if (!goUp || arrived || !doorsClosed)
            return;

        Vector3 next = Vector3.MoveTowards(transform.position, top, speed * Time.deltaTime);
        Vector3 delta = next - transform.position;
        transform.position = next;

        if (rider != null && delta != Vector3.zero)
            rider.Move(delta);

        if (Vector3.Distance(next, top) < 0.01f)
            arrived = true;
    }

    CharacterController FindRiderInside()
    {
        foreach (BoxCollider box in GetComponents<BoxCollider>())
        {
            if (!box.isTrigger)
                continue;

            Vector3 center = box.transform.TransformPoint(box.center);
            Vector3 halfSize = Vector3.Scale(box.size, box.transform.lossyScale) * 0.5f;
            Collider[] hits = Physics.OverlapBox(center, halfSize, box.transform.rotation, ~0, QueryTriggerInteraction.Ignore);

            foreach (Collider hit in hits)
                if (hit.TryGetComponent(out CharacterController cc))
                    return cc;
        }

        return null;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out CharacterController cc))
        {
            rider = cc;
            goUp = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out CharacterController cc) && cc == rider)
            rider = null;
    }
}
