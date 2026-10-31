using UnityEngine;
using System.Collections;

// Block 1 -> Block 2: when the first plate is pressed, the hatch opens.
// Happens only once.
// The cubes live in the chamber from the start rather than being revealed: they are
// enclosed until the hatch opens anyway, and having them present makes the chamber
// testable without running the plate first.
public class CubeDispenser : MonoBehaviour
{
    [SerializeField] Hatch hatch;
    [SerializeField] GameObject[] cubes;
    [SerializeField] float delayBetweenCubes = 0.4f;

    bool dispensed;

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
