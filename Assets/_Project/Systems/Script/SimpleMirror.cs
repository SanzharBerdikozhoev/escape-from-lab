using UnityEngine;

// Flat mirror on a Quad.
// A second camera stands at the mirrored position of the main camera (behind the wall)
// and looks back through the quad. Its picture goes into a RenderTexture on the quad.
// The mirror camera also sees the PlayerBody layer, so the fairy is visible here.
[RequireComponent(typeof(MeshRenderer))]
public class SimpleMirror : MonoBehaviour
{
    [SerializeField] int textureHeight = 1024;

    Camera mainCamera;
    Camera mirrorCamera;
    RenderTexture texture;

    void Start()
    {
        mainCamera = Camera.main;

        Vector3 size = transform.lossyScale;
        texture = new RenderTexture(Mathf.RoundToInt(textureHeight * size.x / size.y), textureHeight, 24);

        mirrorCamera = new GameObject("MirrorCamera").AddComponent<Camera>();
        mirrorCamera.CopyFrom(mainCamera);
        // the mirror shows the fairy (PlayerBody) but not the first-person PRISMA on the camera (FirstPerson):
        // in the mirror the fairy holds her own copy of the PRISMA in her hand
        mirrorCamera.cullingMask = (mainCamera.cullingMask | LayerMask.GetMask("PlayerBody")) & ~LayerMask.GetMask("FirstPerson");
        mirrorCamera.targetTexture = texture;
        mirrorCamera.depth = mainCamera.depth - 1;

        Material material = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        material.mainTexture = texture;
        material.mainTextureScale = new Vector2(-1, 1);   // a mirror swaps left and right
        material.mainTextureOffset = new Vector2(1, 0);
        GetComponent<MeshRenderer>().material = material;
    }

    void LateUpdate()
    {
        Vector3 normal = -transform.forward;               // the visible side of the quad
        Vector3 eye = mainCamera.transform.position;

        // distance from the eye to the mirror plane; behind the mirror -> nothing to render
        float distance = Vector3.Dot(eye - transform.position, normal);
        mirrorCamera.enabled = distance > 0.01f;
        if (!mirrorCamera.enabled) return;

        Vector3 mirroredEye = eye - 2f * distance * normal;
        mirrorCamera.transform.SetPositionAndRotation(mirroredEye, Quaternion.LookRotation(normal, transform.up));

        // frustum exactly through the four corners of the quad:
        // the picture fits the quad and everything behind the mirror (the wall) is cut off by the near plane
        float left = float.MaxValue, right = float.MinValue, bottom = float.MaxValue, top = float.MinValue;
        for (int i = 0; i < 4; i++)
        {
            Vector3 corner = new Vector3(i % 2 - 0.5f, i / 2 - 0.5f, 0f);
            Vector3 p = mirrorCamera.transform.InverseTransformPoint(transform.TransformPoint(corner));
            left = Mathf.Min(left, p.x); right = Mathf.Max(right, p.x);
            bottom = Mathf.Min(bottom, p.y); top = Mathf.Max(top, p.y);
        }
        mirrorCamera.projectionMatrix = Matrix4x4.Frustum(left, right, bottom, top, distance, mainCamera.farClipPlane);
    }

    void OnDestroy()
    {
        if (texture != null) texture.Release();
    }
}
