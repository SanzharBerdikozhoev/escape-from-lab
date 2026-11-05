using UnityEngine;

// Wall button: [E] brings every cube that fell into the maze back to its start
public class WuerfelZurueckholen : MonoBehaviour, IUsable
{
    [Header("References")]
    public Rigidbody[] cubes;      // all cubes that can fall into the maze
    public BoxCollider mazeZone;   // trigger covering the maze (NOT the plate)

    public string Hint => "Würfel zurückholen";

    Vector3[] startPositions;
    Quaternion[] startRotations;

    void Start()
    {
        // Remember where every cube stood at the start
        startPositions = new Vector3[cubes.Length];
        startRotations = new Quaternion[cubes.Length];

        for (int i = 0; i < cubes.Length; i++)
        {
            if (cubes[i] == null) continue;
            startPositions[i] = cubes[i].position;
            startRotations[i] = cubes[i].rotation;
        }
    }

    public void Use()
    {
        int returned = 0;

        for (int i = 0; i < cubes.Length; i++)
        {
            Rigidbody cube = cubes[i];
            if (cube == null) continue;

            // Only cubes that are inside the maze
            if (mazeZone != null && !mazeZone.bounds.Contains(cube.position)) continue;

            cube.linearVelocity = Vector3.zero;
            cube.angularVelocity = Vector3.zero;
            cube.transform.SetPositionAndRotation(startPositions[i], startRotations[i]);
            returned++;
        }

        Debug.Log("Cubes returned: " + returned);
    }
}