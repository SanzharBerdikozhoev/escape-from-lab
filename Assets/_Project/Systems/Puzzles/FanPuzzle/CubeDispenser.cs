using UnityEngine;
using System.Collections;

// Block 1 -> Block 2: when the first plate is pressed, the hatch opens
// and the cubes drop out one after another. Happens only once.
public class CubeDispenser : MonoBehaviour
{
    [SerializeField] Hatch hatch;
    [SerializeField] GameObject[] cubes;
    [SerializeField] float delayBetweenCubes = 0.4f;

    bool dispensed;

    void Awake()
    {
        // hidden until the hatch opens
        foreach (GameObject cube in cubes) cube.SetActive(false);
    }

    public void Dispense()
    {
        if (dispensed) return;
        dispensed = true;

        if (hatch != null) hatch.Open();
        StartCoroutine(DispenseCubes());
    }

    IEnumerator DispenseCubes()
    {
        foreach (GameObject cube in cubes)
        {
            yield return new WaitForSeconds(delayBetweenCubes);
            cube.SetActive(true);
        }
    }
}
