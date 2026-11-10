using UnityEngine;

public class BeamLight : MonoBehaviour
{
    [SerializeField] float hitIntensity = 0.02f;     // light where the beam hits a wall or object
    [SerializeField] float hitRange = 1.5f;
    [SerializeField] bool lightAlongBeam = true;  // weak glow on the walls along the beam
    [SerializeField] float alongIntensity = 0.6f;

    LineRenderer line;
    Light hitLight;
    Light alongLight;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        hitLight = CreateLight("BeamHitLight");
        if (lightAlongBeam)
            alongLight = CreateLight("BeamAlongLight");
    }

    Light CreateLight(string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        var light = go.AddComponent<Light>();
        light.type = LightType.Point;
        light.shadows = LightShadows.None;   // cheap: no shadows
        return light;
    }

    void LateUpdate()
    {
        Vector3 start = line.GetPosition(0);
        Vector3 end = line.GetPosition(1);
        Vector3 dir = (end - start).normalized;
        float length = Vector3.Distance(start, end);
        Color color = line.startColor;

        // Just in front of the hit point, so the light isn't inside the wall.
        hitLight.transform.position = end - dir * 0.1f;
        hitLight.color = color;
        hitLight.intensity = hitIntensity;
        hitLight.range = hitRange;

        if (alongLight != null)
        {
            alongLight.transform.position = (start + end) / 2f;
            alongLight.color = color;
            alongLight.intensity = alongIntensity;
            alongLight.range = length / 2f + 0.5f;
        }
    }
}
