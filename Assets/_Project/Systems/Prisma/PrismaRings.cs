using UnityEngine;

public class PrismaRings : MonoBehaviour
{
    [SerializeField] Transform ring1;
    [SerializeField] Transform ring2;
    [SerializeField] Transform crystal;
    [SerializeField]float ringTilt = 15f; 
    [SerializeField] Prisma prisma;
    [SerializeField] float idleSpeed = 30f; // degrees per second, empty hands
    [SerializeField] float holdSpeed = 540f; // degrees per second, holding an object
    [SerializeField] float acceleration = 900f; // degrees per second (how fast the speed changes)    
    
    bool holding;
    float speed; // current speed

    void OnEnable()
    {
        prisma.Grabbed += OnGrabbed;
        prisma.Released += OnReleased;
    }

    void OnDisable()
    {
        prisma.Grabbed -= OnGrabbed;
        prisma.Released -= OnReleased;
    }

    void Start()
    {
        // a perfectly round ring looks the same at every angle of its own speen
        // tilting makes the spin visible as a wobble
        ring1.localRotation = Quaternion.Euler(ringTilt, 0f, 0f);
        ring2.localRotation = Quaternion.Euler(-ringTilt, 0f, 0f);
    }

    void OnGrabbed(Rigidbody body) => holding = true;
    void OnReleased(Rigidbody body) => holding = false;

    void Update()
    {
        // speed moves toward its target
        float targetSpeed = holding ? holdSpeed : idleSpeed;
        speed = Mathf.MoveTowards(speed, targetSpeed, acceleration * Time.deltaTime);

        float angle = speed * Time.deltaTime;

        Vector3 axis = ring1.parent.forward; 

        // crystal spins around itself
        crystal.Rotate(Vector3.forward, angle * 0.5f, Space.Self);

        //rings spin ar
        ring1.RotateAround(ring1.position, axis, angle);
        ring2.RotateAround(ring2.position, axis, -angle * 1.5f);
;    }
}
