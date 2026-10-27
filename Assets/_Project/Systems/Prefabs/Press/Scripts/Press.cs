using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Press : MonoBehaviour
{
    [SerializeField] bool isDown = false;
    [SerializeField] Vector3 pressDirection = Vector3.down;
    [SerializeField] float travel = 2f;
    [SerializeField] float pressSpeed = 3f;
    [SerializeField] float liftSpeed = 1.5f;
    [SerializeField] LayerMask blockers = ~0;

    const float skin = 0.01f;

    Rigidbody body;
    Vector3 localDirection;
    Vector3 worldDirection;
    Vector3 liftedPosition;
    Vector3 pressedPosition;
    Vector3 halfExtents;
    float reach;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;

        localDirection = pressDirection.normalized;
        worldDirection = transform.TransformDirection(localDirection);

        liftedPosition = body.position;
        pressedPosition = liftedPosition + worldDirection * travel;

        Vector3 extents = MeshSize() * 0.5f;
        reach = Mathf.Abs(Vector3.Dot(extents, localDirection));
        halfExtents = FlattenAlongTravel(extents);
    }

    void FixedUpdate()
    {
        Vector3 target = isDown ? PressTarget() : liftedPosition;
        float step = (isDown ? pressSpeed : liftSpeed) * Time.fixedDeltaTime;

        body.MovePosition(Vector3.MoveTowards(body.position, target, step));
    }

    public void PressDown() => isDown = true;

    public void Lift() => isDown = false;

    Vector3 MeshSize()
    {
        var filter = GetComponent<MeshFilter>();
        if (filter == null || filter.sharedMesh == null)
            return Vector3.one;

        return Vector3.Scale(filter.sharedMesh.bounds.size, transform.lossyScale);
    }

    Vector3 FlattenAlongTravel(Vector3 extents)
    {
        return new Vector3(
            Mathf.Lerp(extents.x - skin, skin, Mathf.Abs(localDirection.x)),
            Mathf.Lerp(extents.y - skin, skin, Mathf.Abs(localDirection.y)),
            Mathf.Lerp(extents.z - skin, skin, Mathf.Abs(localDirection.z)));
    }

    Vector3 PressTarget()
    {
        float distance = Vector3.Distance(body.position, pressedPosition);
        if (distance < skin)
            return pressedPosition;

        if (!Physics.BoxCast(body.position, halfExtents, worldDirection, out RaycastHit hit,
                             transform.rotation, distance + reach, blockers, QueryTriggerInteraction.Ignore))
            return pressedPosition;

        Crushable crushable = hit.collider.GetComponentInParent<Crushable>();

        if (crushable != null && crushable.Hardness == Hardness.Soft)
            crushable.Crush(worldDirection);

        float advance = Mathf.Max(hit.distance - reach - skin, 0f);
        return body.position + worldDirection * advance;
    }
}
