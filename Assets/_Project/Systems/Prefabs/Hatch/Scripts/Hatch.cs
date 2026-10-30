using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Hatch : MonoBehaviour
{
    [SerializeField] bool isOpen = false;
    [SerializeField] Vector3 openDirection = Vector3.right;
    [SerializeField] float openFraction = 1f;
    [SerializeField] float extraDistance = 0.05f;
    [SerializeField] float speed = 2f;

    Rigidbody body;
    Vector3 closedPosition;
    Vector3 openPosition;

    void Start()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true;

        closedPosition = body.position;
        openPosition = closedPosition + OpenOffset();
    }

    void FixedUpdate()
    {
        Vector3 target = isOpen ? openPosition : closedPosition;
        body.MovePosition(Vector3.MoveTowards(body.position, target, speed * Time.fixedDeltaTime));
    }

    Vector3 OpenOffset()
    {
        var filter = GetComponent<MeshFilter>();
        if (filter == null || filter.sharedMesh == null)
            return Vector3.zero;

        Vector3 size = Vector3.Scale(filter.sharedMesh.bounds.size, transform.lossyScale);
        Vector3 direction = openDirection.normalized;
        float distance = Mathf.Abs(Vector3.Dot(size, direction)) * openFraction + extraDistance;

        return transform.TransformDirection(direction) * distance;
    }

    public void Open() => isOpen = true;

    public void Close() => isOpen = false;
}
