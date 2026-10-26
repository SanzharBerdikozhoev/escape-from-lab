using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] bool isOpen = false;
    [SerializeField] Vector3 openDirection = Vector3.left;
    [SerializeField] float openFraction = 1f;
    [SerializeField] float extraDistance = 0.05f;
    [SerializeField] float speed = 2f;

    Vector3 closedPosition;
    Vector3 openPosition;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + OpenOffset();
    }

    void Update()
    {
        Vector3 target = isOpen ? openPosition : closedPosition;
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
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
