using UnityEngine;
using UnityEngine.Rendering;

public class ForestRing : MonoBehaviour
{
    [Header("Welche Objekte")]
    [SerializeField] GameObject[] treePrefabs;   // модели для расстановки

    [Header("Wie viel und wo")]
    [SerializeField] int treeCount = 800;
    [SerializeField] float minRadius = 350f;     // ближний край кольца
    [SerializeField] float maxRadius = 480f;     // дальний край кольца

    [Header("Size")]
    [SerializeField] float baseScale = 3f;
    [SerializeField] float minScaleFactor = 0.8f;
    [SerializeField] float maxScaleFactor = 1.4f;

    [Header("Verbotene Zones (z.B. road)")]
    [SerializeField] Collider[] noSpawnZones;    // например, дорога
    [SerializeField] float zoneMargin = 1f;      // отступ от края зоны в метрах

    [Header("Andere")]
    [SerializeField] int seed = 42;
    [SerializeField] bool castShadows = false;

    void Start()
    {
        Random.InitState(seed);

        for (int i = 0; i < treeCount; i++)
        {
            // 1. Случайная точка на кольце (полярные координаты)
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float radius = Random.Range(minRadius, maxRadius);

            // 2. Перевод в X и Z
            Vector3 position = transform.position + new Vector3(
                Mathf.Sin(angle) * radius,
                0f,
                Mathf.Cos(angle) * radius);

            // 3. Случайные модель, поворот и размер
            GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            float scale = baseScale * Random.Range(minScaleFactor, maxScaleFactor);

            // 4. Точка в запретной зоне? Тогда пропускаем
            if (IsInNoSpawnZone(position)) continue;

            // 5. Создаём объект
            GameObject tree = Instantiate(prefab, position, rotation, transform);
            tree.transform.localScale = Vector3.one * scale;

            if (!castShadows)
            {
                foreach (Renderer r in tree.GetComponentsInChildren<Renderer>())
                    r.shadowCastingMode = ShadowCastingMode.Off;
            }
        }
    }

    bool IsInNoSpawnZone(Vector3 point)
    {
        foreach (Collider zone in noSpawnZones)
        {
            if (zone == null) continue;

            // Ближайшая к точке точка коллайдера
            Vector3 closest = zone.ClosestPoint(point);

            // Если расстояние меньше отступа — точка внутри зоны или слишком близко
            if (Vector3.Distance(closest, point) < zoneMargin)
                return true;
        }
        return false;
    }
}