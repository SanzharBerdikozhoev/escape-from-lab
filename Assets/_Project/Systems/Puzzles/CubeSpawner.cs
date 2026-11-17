using UnityEngine;

// Drops a cube and keeps exactly one of its cubes in play: a new one falls only after the old one dissolved.
// That keeps cubes scarce while a lost throw is never a dead end.
public class CubeSpawner : MonoBehaviour
{
    [SerializeField] GameObject cubeTemplate;     // a ready cube kept inactive; copies of it are dropped
    [SerializeField] Transform spawnPoint;
    [SerializeField] float respawnDelay = 0.75f;

    SpawnedCube current;
    float spawnAt = -1f;

    void Start()
    {
        cubeTemplate.SetActive(false);
        Spawn();
    }

    void Update()
    {
        if (spawnAt < 0f || Time.time < spawnAt)
            return;

        spawnAt = -1f;
        Spawn();
    }

    public void CubeLost(SpawnedCube cube)
    {
        if (cube != current)
            return;

        current = null;
        spawnAt = Time.time + respawnDelay;
    }

    void Spawn()
    {
        GameObject cube = Instantiate(cubeTemplate, spawnPoint.position, spawnPoint.rotation);
        cube.SetActive(true);   // Scalable reads its base size in Awake, which runs here
        current = cube.AddComponent<SpawnedCube>();
        current.Owner = this;
    }
}
