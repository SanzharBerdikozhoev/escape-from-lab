using UnityEngine;

public class FanFeedback : MonoBehaviour
{
    [Header("Rotor")]
    [SerializeField] Transform[] rotorParts;
    [SerializeField] Transform pivot;
    [SerializeField] float maxSpeed = 900f; 
    [SerializeField] MainFan mainFan;
    [SerializeField]  float spinUpRate = 0.8f; // how quickly the fan reaches its target speed (speed gained per second)
    [SerializeField] float slowDownRate = 0.3f; // speed lost per second 

    [Header("Test")]
    [SerializeField] bool overridePower;
    [SerializeField, Range(0f, 1f)] float testPower = 1f;

    float speed01;    // current speed: 0 = stopped, 1 = full
    void Update()
    {
        float target = overridePower ? testPower : mainFan.Power;
        float rate = target > speed01 ? spinUpRate : slowDownRate;
        speed01 = Mathf.MoveTowards(speed01, target, rate * Time.deltaTime);
        float angle = speed01 * maxSpeed * Time.deltaTime;

        Vector3 point = pivot.GetComponent<Renderer>().bounds.center;
        Vector3 axis = pivot.parent.TransformDirection(Vector3.up);

        foreach (Transform rotor in rotorParts)
        {
            rotor.RotateAround(point, axis, angle);
        }
    }
}
