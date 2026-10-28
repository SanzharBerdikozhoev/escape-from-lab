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
    Vector3 top;
    bool arrived;
    float doorOpen;                   // 0 = closed, 1 = open
    CharacterController rider;        // the player standing in the lift
    Vector3 leftClosed, rightClosed;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;   // moved by code, not by physics
        top = transform.position + Vector3.up * height;
        if (doorLeft != null) leftClosed = doorLeft.localPosition;
        if (doorRight != null) rightClosed = doorRight.localPosition;
        doorOpen = startOnPlay ? 0f : 1f;   // waiting for the player: doors open
    }

    void Update()
    {
        bool playerInside = rider != null || startOnPlay;

        // Doors: open while nobody is inside and after arriving, closed while the player rides.
        bool wantOpen = arrived || !playerInside;
        doorOpen = Mathf.MoveTowards(doorOpen, wantOpen ? 1f : 0f, doorSpeed / openDistance * Time.deltaTime);
        Vector3 offset = slideDirection.normalized * openDistance * doorOpen;
        if (doorLeft != null) doorLeft.localPosition = leftClosed - offset;
        if (doorRight != null) doorRight.localPosition = rightClosed + offset;

        // The lift goes up only with the player inside and the doors fully closed.
        if (!playerInside || arrived || doorOpen > 0f)
            return;

        Vector3 next = Vector3.MoveTowards(transform.position, top, speed * Time.deltaTime);
        Vector3 delta = next - transform.position;
        transform.position = next;

        // Carry the player in the same frame: a CharacterController does not ride moving platforms by itself.
        if (rider != null)
            rider.Move(delta);

        if (Vector3.Distance(next, top) < 0.01f)
            arrived = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out CharacterController cc))
            rider = cc;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out CharacterController cc) && cc == rider)
            rider = null;
    }
}
