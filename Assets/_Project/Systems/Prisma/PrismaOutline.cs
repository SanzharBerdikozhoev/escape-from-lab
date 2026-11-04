using UnityEngine;

public class PrismaOutline : MonoBehaviour
{
    [SerializeField] Prisma prisma;
    [SerializeField] Material outlineMaterial;
    [SerializeField] float thickness = 0.06f; // copy is 6% bigger

    GameObject copy;
    MeshFilter copyFilter;

    void Awake()
    {
        copy = new GameObject("Outline");
        copyFilter = copy.AddComponent<MeshFilter>();
        MeshRenderer copyRenderer = copy.AddComponent<MeshRenderer>();
        copyRenderer.material = outlineMaterial;
        copyRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        copy.transform.SetParent(transform, false);
        copy.SetActive(false);
    }

    void OnEnable() 
    {
        prisma.Grabbed += Show;
        prisma.Released += Hide;
    }

    void OnDisable()
    {
        prisma.Grabbed -= Show;
        prisma.Released -= Hide;
    }

    void Show(Rigidbody body)
    {
        MeshFilter source = body.GetComponent<MeshFilter>();
        if (source == null) return; // nothing to copy

        copyFilter.sharedMesh = source.sharedMesh;

        // child of the held object: movesm turns and grows with it
        copy.transform.SetParent(body.transform, false);

        // scale around the centre of the mesh: p' = c + k * (p - c)
        float k = 1f + thickness;
        Vector3 c = source.sharedMesh.bounds.center;
        copy.transform.localScale = Vector3.one * k;
        copy.transform.localPosition = c * (1f - k);
        copy.transform.localRotation = Quaternion.identity;

        copy.SetActive(true);
    }

    void Hide(Rigidbody body)
    {
        copy.SetActive(false);
        copy.transform.SetParent(transform, false);
    }
}
