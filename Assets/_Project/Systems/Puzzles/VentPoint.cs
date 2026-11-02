using UnityEngine;

// Put on a VentilationTube path point to make something happen to the object passing it.
public class VentPoint : MonoBehaviour
{
    public enum Action { Beam, Slit }

    [SerializeField] Action action = Action.Beam;

    [Header("Beam")]
    [SerializeField] ResizeBeam beam;              // the laser crossing the pipe at this point

    [Header("Slit")]
    [Range(0, 2)] [SerializeField] int maxPassStep = 0;   // largest size that falls through: 0 = S, 1 = M, 2 = L
    [SerializeField] float dropSpeed = 1f;

    public Vector3 DropVelocity => Vector3.down * dropSpeed;

    // true = the object leaves the vent here.
    public bool Process(Rigidbody body)
    {
        Scalable scalable = body.GetComponent<Scalable>();

        if (action == Action.Beam)
        {
            if (scalable != null && beam != null)
                beam.Apply(scalable);
            return false;
        }

        // Judged by size step, not by the current scale: an object a beam just grew is still
        // animating towards its new size and would otherwise slip through looking small.
        return scalable != null && scalable.Step <= maxPassStep;
    }
}
