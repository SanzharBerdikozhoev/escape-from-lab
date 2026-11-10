using UnityEngine;

// Puts the player back on this point, e.g. after a deadly laser (LaserReceiver -> onPressed -> Respawn).
public class RespawnPoint : MonoBehaviour
{
    public void Respawn()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null) return;

        // The CharacterController keeps its own position: switch it off while moving the player,
        // otherwise it puts him straight back where he died.
        CharacterController controller = player.GetComponent<CharacterController>();
        if (controller != null) controller.enabled = false;
        player.transform.position = transform.position;
        if (controller != null) controller.enabled = true;
    }
}
