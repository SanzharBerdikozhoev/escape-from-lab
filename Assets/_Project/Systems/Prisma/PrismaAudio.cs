using UnityEngine;

public class PrismaAudio : MonoBehaviour
{
    [SerializeField] Prisma prisma;
    [SerializeField] AudioSource oneShots;
    [SerializeField] AudioSource holdLoop;

    [Header("Clips")]
    [SerializeField] AudioClip grab;
    [SerializeField] AudioClip release;
    [SerializeField] AudioClip throwClip;
    [SerializeField] AudioClip resize;
    [SerializeField] AudioClip refuse;

    [Header("Hold hum")]
    [SerializeField] float lightPitch = 1.2f; // light obj
    [SerializeField] float heavyPitch = 0.7f; // as heacy as Prisma can carry

    Rigidbody held;

    void OnEnable()
    {
        prisma.Grabbed += OnGrabbed;
        prisma.Released += OnReleased;
        prisma.Thrown += OnThrown;
        prisma.Scaled += OnScaled;
        prisma.Refused += OnRefused;
    }

    void OnDisable()
    {
        prisma.Grabbed -= OnGrabbed;
        prisma.Released -= OnReleased;
        prisma.Thrown -= OnThrown;
        prisma.Scaled -= OnScaled;
        prisma.Refused -= OnRefused;
    }

    void Play(AudioClip clip, float pitch)
    {
        if (clip == null) return;
        oneShots.pitch = pitch * Random.Range(0.9f, 1.05f);
        oneShots.PlayOneShot(clip);
    } 

    void OnGrabbed(Rigidbody body)
    {
        held = body;
        Play(grab, 1f);
        holdLoop.Play();
    }

    void OnReleased(Rigidbody body)
    {
        held = null;
        Play(release, 1f);
        holdLoop.Stop();
    }

    void OnThrown(Rigidbody body) => Play(throwClip, 1f);
    void OnScaled(Rigidbody body, bool grew) => Play(resize, grew ? 0.8f : 1.25f);
    void OnRefused(Rigidbody body) => Play(refuse, 1f);

    void Update()
    {
        if (held == null) return;

        float t = Mathf.Clamp01(held.mass / prisma.maxCarryMass);
        holdLoop.pitch = Mathf.Lerp(lightPitch, heavyPitch, t); 
    }
}
