using UnityEngine;

public class LaserReflector : MonoBehaviour {
    public Vector3 OutDirection
    {
        get
        {
            Vector3 d = transform.forward;
            d.y = 0f;
            return d.normalized;
        }
    }
}