using UnityEngine;
using UnityEngine.Rendering;

// Verteilt Wolken zufällig am Himmel und lässt sie langsam mit dem Wind treiben
public class CloudField : MonoBehaviour
{
    [Header("Welche Wolken")]
    [SerializeField] GameObject[] cloudPrefabs;           // z. B. das Prefab "Cloud"

    [Header("Wie viele und wo")]
    [SerializeField] int cloudCount = 25;
    [SerializeField] float minRadius = 80f;               // minimaler Abstand vom Mittelpunkt
    [SerializeField] float maxRadius = 700f;              // maximaler Abstand vom Mittelpunkt
    [SerializeField] float minHeight = 100f;              // niedrigste Wolke
    [SerializeField] float maxHeight = 180f;              // höchste Wolke

    [Header("Größe")]
    [SerializeField] float minSize = 0.8f;
    [SerializeField] float maxSize = 2.5f;

    [Header("Seltsame Wolken (Kaskade)")]
    [Range(0f, 1f)]
    [SerializeField] float strangeChance = 0.15f;         // Anteil seltsamer Wolken (0.15 = 15 %)

    [Header("Wind")]
    [SerializeField] Vector3 windDirection = new Vector3(1f, 0f, 0.3f);
    [SerializeField] float windSpeed = 2f;                // Meter pro Sekunde

    [Header("Sonstiges")]
    [SerializeField] int seed = 5;
    [SerializeField] bool castShadows = true;             // Wolkenschatten auf dem Feld

    void Start()
    {
        Random.InitState(seed); // gleiche Zahl = gleicher Himmel bei jedem Start

        for (int i = 0; i < cloudCount; i++)
        {
            CreateCloud();
        }
    }

    void Update()
    {
        // Das ganze Wolkenfeld treibt langsam mit dem Wind
        Vector3 step = windDirection.normalized * windSpeed * Time.deltaTime;
        transform.position = transform.position + step;
    }

    // Erzeugt eine einzelne Wolke an einer zufälligen Stelle
       // Erzeugt eine einzelne Wolke an einer zufälligen Stelle
    void CreateCloud()
    {
        // 1. Zufällige Richtung und Entfernung (Polarkoordinaten)
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float radius = RandomRadius();
        float height = Random.Range(minHeight, maxHeight);

        // 2. Umrechnung in X und Z, dazu die Höhe als Y
        float x = Mathf.Sin(angle) * radius;
        float z = Mathf.Cos(angle) * radius;
        Vector3 position = transform.position + new Vector3(x, height, z);

        // 3. Zufälliges Modell und Größe
        GameObject prefab = cloudPrefabs[Random.Range(0, cloudPrefabs.Length)];
        float size = Random.Range(minSize, maxSize);
        Vector3 scale = new Vector3(size, size, size);

        // 4. Seltsame Wolke? Dann Form verzerren
        if (Random.value < strangeChance)
        {
            if (Random.value < 0.5f)
            {
                // hoher Turm
                scale = new Vector3(size, size * Random.Range(3f, 4.5f), size);
            }
            else
            {
                // flache Scheibe
                scale = new Vector3(size * 2.5f, size * 0.3f, size * 2.5f);
            }
        }

        // 5. Wolke erzeugen und einstellen (ohne Drehung)
        GameObject cloud = Instantiate(prefab, transform);
        cloud.transform.position = position;
        cloud.transform.localScale = scale;

        // 6. Schatten ein- oder ausschalten
        if (!castShadows)
        {
            foreach (Renderer r in cloud.GetComponentsInChildren<Renderer>())
                r.shadowCastingMode = ShadowCastingMode.Off;
        }
    }

    // Zufälliger Abstand mit gleichmäßiger Dichte über die Fläche:
    // Außen ist der Ring größer, deshalb wird mit der Quadratwurzel gerechnet
    float RandomRadius()
    {
        float min2 = minRadius * minRadius;
        float max2 = maxRadius * maxRadius;
        return Mathf.Sqrt(Random.Range(min2, max2));
    }
}