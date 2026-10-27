using UnityEngine;

public enum Hardness { Soft, Hard }

public class Crushable : MonoBehaviour
{
    [SerializeField] Hardness hardness = Hardness.Soft;
    [SerializeField] float squashFactor = 0.5f;
    [SerializeField] float crushSpeed = 4f;
    [SerializeField] PhysicsMaterial softSurface;
    [SerializeField] PhysicsMaterial hardSurface;

    public Hardness Hardness => hardness;
    public bool IsCrushed { get; private set; }

    Rigidbody body;
    Vector3 baseScale;
    Vector3 targetScale;
    Vector3 meshSize;
    Vector3 crushDirection;
    int squashedAxis;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        baseScale = transform.localScale;
        meshSize = MeshSize();
        targetScale = baseScale;
        ApplySurface();
    }

    void Update()
    {
        if (transform.localScale == targetScale)
            return;

        Vector3 previous = transform.localScale;
        transform.localScale = Vector3.MoveTowards(previous, targetScale, crushSpeed * Time.deltaTime);

        float lift = (previous[squashedAxis] - transform.localScale[squashedAxis]) * meshSize[squashedAxis] * 0.5f;
        transform.position += crushDirection * lift;

        if (body != null)
            body.WakeUp();
    }

    public void Crush(Vector3 worldDirection)
    {
        if (hardness == Hardness.Hard || IsCrushed)
            return;

        IsCrushed = true;
        crushDirection = worldDirection.normalized;

        squashedAxis = DominantAxis(transform.InverseTransformDirection(crushDirection));
        int spread = (squashedAxis + 1) % 3;

        Vector3 factors = Vector3.one;
        factors[squashedAxis] = squashFactor;
        factors[spread] = 1f / squashFactor;

        targetScale = Vector3.Scale(baseScale, factors);
    }

    Vector3 MeshSize()
    {
        var filter = GetComponent<MeshFilter>();
        if (filter == null || filter.sharedMesh == null)
            return Vector3.one;

        return filter.sharedMesh.bounds.size;
    }

    static int DominantAxis(Vector3 direction)
    {
        float x = Mathf.Abs(direction.x);
        float y = Mathf.Abs(direction.y);
        float z = Mathf.Abs(direction.z);

        if (x >= y && x >= z)
            return 0;

        return y >= z ? 1 : 2;
    }

    public void Restore()
    {
        IsCrushed = false;
        targetScale = baseScale;
    }

    public void MakeSoft() => SetHardness(Hardness.Soft);

    public void MakeHard() => SetHardness(Hardness.Hard);

    void SetHardness(Hardness value)
    {
        hardness = value;
        ApplySurface();
    }

    void ApplySurface()
    {
        PhysicsMaterial surface = hardness == Hardness.Hard ? hardSurface : softSurface;
        if (surface == null)
            return;

        foreach (Collider collider in GetComponents<Collider>())
            collider.sharedMaterial = surface;
    }
}
