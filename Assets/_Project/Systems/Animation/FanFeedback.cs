using UnityEngine;

public class FanFeedback : MonoBehaviour
{
    [Header("Rotor")]
    [SerializeField] Transform[] rotorParts;
    [SerializeField] Transform pivot;
    [SerializeField] float maxSpeed = 900f; // full speed in degrees per second
    [SerializeField] MainFan mainFan;
    [SerializeField]  float spinUpRate = 0.8f; // how quickly the fan reaches its target speed (speed gained per second)
    [SerializeField] float slowDownRate = 0.3f; // speed lost per second 

    [Header("Test")]
    [SerializeField] bool overridePower;
    [SerializeField, Range(0f, 1f)] float testPower = 1f;

    [Header("Hum")]
    [SerializeField] AudioSource hum;
    [SerializeField] float minPitch = 0.5f;    // slow rotor = low tone
    [SerializeField] float maxPitch = 1.1f;    // full speed = a bit higher than recorded
    [SerializeField] float maxVolume = 0.8f;

    [Header("Air particles")]
    [SerializeField] ParticleSystem airParticles;
    [SerializeField] float maxPatricleRate = 80f;
    [SerializeField] float maxPatricleSpeed = 8f;

    float speed01;    // current speed: 0 = stopped, 1 = full

     void Start()
    {
        if (mainFan == null)
            Debug.LogWarning($"{name}: FanFeedback has no Main Fan assigned", this);
    }

    void Update()
    {
        if (pivot == null || hum == null) return;
        float target = overridePower ? testPower : (mainFan != null ? mainFan.Power : 0f);
        float rate = target > speed01 ? spinUpRate : slowDownRate;
        speed01 = Mathf.MoveTowards(speed01, target, rate * Time.deltaTime);

        if (airParticles != null)
        {
            var emission = airParticles.emission;
            emission.rateOverTime = maxPatricleRate * speed01; // more power = more particles

            var main = airParticles.main;
            float v = maxPatricleSpeed * speed01;
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f * v, v); //  each particle gets a random speed between 60 - 100 %
        }

        float angle = speed01 * maxSpeed * Time.deltaTime;

        Vector3 point = pivot.GetComponent<Renderer>().bounds.center;
        Vector3 axis = pivot.parent.TransformDirection(Vector3.up);

        foreach (Transform rotor in rotorParts)
        {
            rotor.RotateAround(point, axis, angle);
        }

        hum.pitch = Mathf.Lerp(minPitch, maxPitch, speed01);
        hum.volume = maxVolume * speed01;

        if (speed01 > 0.01f && !hum.isPlaying) hum.Play();
        else if (speed01 <= 0.01f && hum.isPlaying) hum.Stop();
    }
}
