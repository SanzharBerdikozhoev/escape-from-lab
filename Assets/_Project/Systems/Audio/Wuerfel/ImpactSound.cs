using UnityEngine;

public class ImpactSound : MonoBehaviour
{
    [SerializeField] AudioClip[] clips;
    [SerializeField] float minSpeed = 1f;
    [SerializeField] float maxSpeed = 8f;


    void OnCollisionEnter(Collision collision)
    {
        float speed = collision.relativeVelocity.magnitude;
        if (speed < minSpeed || clips.Length == 0)
            return;

        float volume = Mathf.InverseLerp(minSpeed, maxSpeed, speed);
        AudioClip clip = clips[Random.Range(0, clips.Length)];
        AudioSource.PlayClipAtPoint(clip, transform.position, volume);
    }
}
