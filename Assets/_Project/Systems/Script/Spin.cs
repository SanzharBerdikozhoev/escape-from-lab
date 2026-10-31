using UnityEngine;

public class Spin : MonoBehaviour
{
    public float speed = 360f;   // degrees per second

    Vector3 startAngles;
    float y;

    void Start()
    {
        startAngles = transform.localEulerAngles;   // X and Z stay as set in the Inspector
        y = startAngles.y;
    }

    void Update()
    {
        y += speed * Time.deltaTime;
        transform.localEulerAngles = new Vector3(startAngles.x, y, startAngles.z);
    }
}
