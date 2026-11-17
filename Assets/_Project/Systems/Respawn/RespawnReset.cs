using System.Collections.Generic;
using UnityEngine;

public class RespawnReset : MonoBehaviour
{
    static readonly List<RespawnReset> all = new List<RespawnReset>();

    Rigidbody body;
    Scalable scalable;

    Vector3 savedPosition;
    Quaternion savedRotation;
    int savedStep;

    public static void SaveAll()
    {
        foreach (RespawnReset item in all)
            item.Save();
    }

    public static void RestoreAll()
    {
        foreach (RespawnReset item in all)
            item.Restore();
    }

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        scalable = GetComponent<Scalable>();
    }

    void Start() => Save();

    void OnEnable() => all.Add(this);

    void OnDisable() => all.Remove(this);

    void Save()
    {
        savedPosition = transform.position;
        savedRotation = transform.rotation;

        if (scalable != null)
            savedStep = scalable.Step;
    }

    public void Restore()
    {
        if (scalable != null)
            scalable.SetStepInstantly(savedStep);

        transform.SetPositionAndRotation(savedPosition, savedRotation);

        if (body != null)
        {
            body.position = savedPosition;
            body.rotation = savedRotation;
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
    }
}
