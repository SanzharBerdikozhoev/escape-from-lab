using UnityEngine;

// A wall with a rectangular hole, built from four box segments instead of a cut mesh.
// Drag the numbers in the inspector and the wall rebuilds itself, colliders included.
//
// Local axes: X is the width, Y is the height, Z is the thickness.
// The wall is centred on this object, so the hole offset is measured from the centre.
[ExecuteAlways]
public class WallWithHole : MonoBehaviour
{
    [Header("Wall")]
    [SerializeField] Vector3 size = new Vector3(17f, 5f, 1f);

    [Header("Hole")]
    [SerializeField] Vector2 holeCenter = new Vector2(6.5f, 1.5f);
    [SerializeField] Vector2 holeSize = new Vector2(1f, 1f);

    [Header("Parts (filled by Create the missing parts)")]
    [SerializeField] Transform top;
    [SerializeField] Transform bottom;
    [SerializeField] Transform left;
    [SerializeField] Transform right;

    [Header("Frames (optional, assign your bevelled prefab)")]
    [SerializeField] Transform frontFrame;   // sits on the -Z face
    [SerializeField] Transform backFrame;    // sits on the +Z face

    [Header("Look")]
    [SerializeField] Material material;

    const float minimum = 0.001f;

    void OnValidate()
    {
        Clamp();

        // Unity forbids creating or destroying objects inside OnValidate,
        // so the rebuild waits one editor tick.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this == null) return;
            Rebuild();
        };
#else
        Rebuild();
#endif
    }

    void Clamp()
    {
        size = new Vector3(
            Mathf.Max(size.x, minimum),
            Mathf.Max(size.y, minimum),
            Mathf.Max(size.z, minimum));

        holeSize = new Vector2(
            Mathf.Clamp(holeSize.x, 0f, size.x),
            Mathf.Clamp(holeSize.y, 0f, size.y));

        // the hole may touch an edge but never hang outside the wall
        float reachX = (size.x - holeSize.x) * 0.5f;
        float reachY = (size.y - holeSize.y) * 0.5f;
        holeCenter = new Vector2(
            Mathf.Clamp(holeCenter.x, -reachX, reachX),
            Mathf.Clamp(holeCenter.y, -reachY, reachY));
    }

    public void Rebuild()
    {
        float halfWidth = size.x * 0.5f;
        float halfHeight = size.y * 0.5f;

        float holeLeft = holeCenter.x - holeSize.x * 0.5f;
        float holeRight = holeCenter.x + holeSize.x * 0.5f;
        float holeBottom = holeCenter.y - holeSize.y * 0.5f;
        float holeTop = holeCenter.y + holeSize.y * 0.5f;

        // Top and bottom run the full width of the wall...
        Place(top,
            new Vector3(0f, (holeTop + halfHeight) * 0.5f, 0f),
            new Vector3(size.x, halfHeight - holeTop, size.z));

        Place(bottom,
            new Vector3(0f, (holeBottom - halfHeight) * 0.5f, 0f),
            new Vector3(size.x, holeBottom + halfHeight, size.z));

        // ...so the side pieces only have to fill the height of the hole.
        Place(left,
            new Vector3((holeLeft - halfWidth) * 0.5f, holeCenter.y, 0f),
            new Vector3(holeLeft + halfWidth, holeSize.y, size.z));

        Place(right,
            new Vector3((holeRight + halfWidth) * 0.5f, holeCenter.y, 0f),
            new Vector3(halfWidth - holeRight, holeSize.y, size.z));

        PlaceFrame(frontFrame, -size.z * 0.5f);
        PlaceFrame(backFrame, size.z * 0.5f);
    }

    void Place(Transform part, Vector3 position, Vector3 scale)
    {
        if (part == null) return;

        // A segment with nothing left of it means the hole reaches that edge
        bool needed = scale.x > minimum && scale.y > minimum;
        if (part.gameObject.activeSelf != needed) part.gameObject.SetActive(needed);
        if (!needed) return;

        part.localPosition = position;
        part.localRotation = Quaternion.identity;
        part.localScale = scale;
    }

    void PlaceFrame(Transform frame, float z)
    {
        if (frame == null) return;

        bool needed = holeSize.x > minimum && holeSize.y > minimum;
        if (frame.gameObject.activeSelf != needed) frame.gameObject.SetActive(needed);
        if (!needed) return;

        frame.localPosition = new Vector3(holeCenter.x, holeCenter.y, z);

        // Only the face of the frame follows the hole; its thickness, and with it
        // the width of the bevel, is left alone.
        var filter = frame.GetComponent<MeshFilter>();
        Vector3 face = filter != null && filter.sharedMesh != null
            ? filter.sharedMesh.bounds.size
            : Vector3.one;

        frame.localScale = new Vector3(
            face.x > minimum ? holeSize.x / face.x : 1f,
            face.y > minimum ? holeSize.y / face.y : 1f,
            frame.localScale.z);
    }

    [ContextMenu("Create the missing parts")]
    public void CreateParts()
    {
        if (top == null) top = NewSegment("Top");
        if (bottom == null) bottom = NewSegment("Bottom");
        if (left == null) left = NewSegment("Left");
        if (right == null) right = NewSegment("Right");

        Clamp();
        Rebuild();
    }

    Transform NewSegment(string name)
    {
        var segment = GameObject.CreatePrimitive(PrimitiveType.Cube);
        segment.name = name;
        segment.transform.SetParent(transform, false);

        if (material != null)
            segment.GetComponent<MeshRenderer>().sharedMaterial = material;

#if UNITY_EDITOR
        UnityEditor.Undo.RegisterCreatedObjectUndo(segment, "Create wall part");
#endif
        return segment.transform;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.color = Color.white;
        Gizmos.DrawWireCube(Vector3.zero, size);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(
            new Vector3(holeCenter.x, holeCenter.y, 0f),
            new Vector3(holeSize.x, holeSize.y, size.z * 1.01f));
    }
}
