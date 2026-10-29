using System.Collections;
using UnityEngine;


public class SteamValve : MonoBehaviour, IBenutzbar
{
    [Header("References")]
    public Transform wheel;                 // empty pivot that rotates (model is its child)
    public ParticleSystem steam;            // the leak at the pipe

    [Header("Animation")]
    public float turnAngle = 270f;          // degrees, more than 180 on purpose
    public float turnDuration = 1.2f;       // seconds
    public Vector3 turnAxis = Vector3.up;   // local axis of the wheel

    bool closed;
    bool turning;
    float startRate;

    // IBenutzbar: text shown as "[E] ..."
    public string Hinweis => closed ? "Ventil ist zu" : "Ventil schließen";

    void Start()
    {
        startRate = steam.emission.rateOverTimeMultiplier;
    }

    // IBenutzbar: called by Interaktion when the player presses E
    [ContextMenu("Benutzen")]
    public void Benutzen()
    {
        Debug.Log("SteamValve: Benutzen aufgerufen");
        if (closed || turning) return;
        StartCoroutine(Turn());
    }

    IEnumerator Turn()
    {
        turning = true;
        Quaternion startRotation = wheel.localRotation;
        var emission = steam.emission;

        for (float time = 0f; time < turnDuration; time += Time.deltaTime)
        {
            float t = time / turnDuration;          // 0 → 1
            float eased = t * t * (3f - 2f * t);    // smoothstep: slow start, slow end

            wheel.localRotation = startRotation * Quaternion.AngleAxis(turnAngle * eased, turnAxis);

            // Steam gets weaker while the valve closes
            emission.rateOverTimeMultiplier = startRate * (1f - eased);
            yield return null;                       // continue next frame
        }

        wheel.localRotation = startRotation * Quaternion.AngleAxis(turnAngle, turnAxis);
        emission.enabled = false;                    // existing particles fade out naturally
        closed = true;
        turning = false;
    }
}