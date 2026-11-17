using UnityEngine;

// Added by a CubeSpawner to every cube it drops, so dissolving the cube asks that spawner for a new one.
public class SpawnedCube : MonoBehaviour
{
    public CubeSpawner Owner { get; set; }

    bool dissolved;   // several beams can touch the cube in the same physics step

    public void Dissolve()
    {
        if (dissolved)
            return;

        dissolved = true;
        if (Owner != null)
            Owner.CubeLost(this);

        Destroy(gameObject);
    }
}
