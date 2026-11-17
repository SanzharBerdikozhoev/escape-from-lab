using UnityEngine;

public class MirrorCamera : MonoBehaviour
{
    [SerializeField] Transform mirror; // the Quad
    Camera playerCamera; 
    Camera mirrorCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerCamera = Camera.main;
        mirrorCamera = GetComponent<Camera>();

        // Every lift shares one render texture asset. With two lifts in a scene both cameras would
        // draw into it and one mirror would show the other's reflection, so each mirror gets its own.
        if (mirrorCamera.targetTexture != null)
        {
            var own = new RenderTexture(mirrorCamera.targetTexture.descriptor) { name = name + " Mirror" };
            mirrorCamera.targetTexture = own;
            Renderer view = mirror.GetComponent<Renderer>();
            if (view != null)
                view.material.mainTexture = own;   // .material is this renderer's own copy
        }
    }

    void LateUpdate()
    {
        Vector3 normal = -mirror.forward; // the visible side of the quad
        Vector3 eye = playerCamera.transform.position;
        float distance = Vector3.Dot(eye - mirror.position, normal);

        transform.position = eye - 2f * distance * normal;

        transform.rotation = Quaternion.LookRotation(normal, mirror.up);

        float left = float.MaxValue, right = float.MinValue, bottom = float.MaxValue, top = float.MinValue;
        for (int i = 0; i < 4; i++)
        {
            Vector3 corner = new Vector3(i % 2 - 0.5f, i / 2 - 0.5f, 0f);
            Vector3 p = Quaternion.Inverse(transform.rotation) * (mirror.TransformPoint(corner) - transform.position);
            left = Mathf.Min(left, p.x); right = Mathf.Max(right, p.x);
            bottom = Mathf.Min(bottom, p.y); top = Mathf.Max(top, p.y);
        }
        mirrorCamera.projectionMatrix = Matrix4x4.Frustum(left, right, bottom, top, distance, playerCamera.farClipPlane);
    }
}
