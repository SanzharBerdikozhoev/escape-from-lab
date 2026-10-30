using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Ladder : MonoBehaviour
{
    [SerializeField] float climbSpeed = 3f;

    public float ClimbSpeed => climbSpeed;

    void Reset() => GetComponent<Collider>().isTrigger = true;

    void OnTriggerEnter(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();
        if (player != null)
            player.Ladder = this;
    }

    void OnTriggerExit(Collider other)
    {
        Player player = other.GetComponentInParent<Player>();
        if (player != null && player.Ladder == this)
            player.Ladder = null;
    }
}
