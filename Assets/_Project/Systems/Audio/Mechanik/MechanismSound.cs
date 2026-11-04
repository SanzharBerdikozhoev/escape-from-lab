using UnityEngine;

// Plays open/close sounds for a door, hatch or other mechanism.
// Works AUTOMATICALLY: watches the moving part and notices when it starts
// moving away from its closed pose (open) or back to it (close).
// The door/hatch script does NOT need to be changed.
// The game must start with the door/hatch CLOSED.
[RequireComponent(typeof(AudioSource))]
public class MechanismSound : MonoBehaviour
{
    [Header("Sounds")]
    public AudioClip openSound;
    public AudioClip closeSound;                  // can stay empty (e.g. hatch)
    [Range(0f, 1f)] public float volume = 1f;

    [Header("Watching")]
    public Transform movingPart;                  // the part that moves; empty = this object
    public float threshold = 0.001f;              // smaller movements are ignored

    AudioSource source;
    Vector3 closedPosition;
    Quaternion closedRotation;
    float lastDistance;
    int lastDirection;                            // +1 = opening, -1 = closing, 0 = not moved yet

    void Awake()
    {
        source = GetComponent<AudioSource>();
        if (movingPart == null) movingPart = transform;

        // Remember the closed pose at the start of the game
        closedPosition = movingPart.localPosition;
        closedRotation = movingPart.localRotation;
    }

    void Update()
    {
        // How far is the part from its closed pose? (metres + degrees)
        float distance = Vector3.Distance(movingPart.localPosition, closedPosition)
                       + Quaternion.Angle(movingPart.localRotation, closedRotation) * 0.01f;

        float change = distance - lastDistance;
        lastDistance = distance;

        int direction = 0;
        if (change > threshold) direction = 1;         // moving away  -> opening
        else if (change < -threshold) direction = -1;  // moving back  -> closing

        // Play only when a NEW movement starts, not every frame
        if (direction != 0 && direction != lastDirection)
        {
            if (direction == 1) PlayOpen();
            else PlayClose();
            lastDirection = direction;
        }
    }

    [ContextMenu("Test Open")]
    public void PlayOpen()
    {
        Play(openSound);
    }

    [ContextMenu("Test Close")]
    public void PlayClose()
    {
        Play(closeSound);
    }

    void Play(AudioClip clip)
    {
        if (clip == null) return;   // no sound assigned -> stay silent, no error

        source.Stop();              // stop a sound that is still running
        source.clip = clip;
        source.volume = volume;
        source.Play();
    }
}