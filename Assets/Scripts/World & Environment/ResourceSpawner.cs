using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class ResourceSpawner : MonoBehaviour
{
    public static ResourceSpawner Instance { get; private set; }

    [Header("Spawn Prefabs")]
    public GameObject[] normalResources;  // tài nguyên cơ bản (cỏ, đá, cây...)
    public GameObject[] rainyBonus;       // tài nguyên đặc biệt (chỉ spawn khi mưa, ví dụ: cá)

    [Header("Spawn Settings")]
    public Vector2 spawnAreaMin = new(-10f, -5f);  // góc dưới trái khu vực spawn
    public Vector2 spawnAreaMax = new(10f, 5f);    // góc trên phải khu vực spawn
    public int maxNormalCount = 10;     // số lượng tối đa resource thường
    public int maxRainyBonusCount = 5;  // số lượng tối đa resource bonus

    // Danh sách các resource đang tồn tại
    private readonly List<GameObject> activeNormal = new();
    private readonly List<GameObject> activeRainy = new();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void TryDailyRespawn()
    {
        SpawnBatch(normalResources, activeNormal, maxNormalCount);

        if (WeatherManager.Instance != null && WeatherManager.Instance.IsRaining())
            SpawnBatch(rainyBonus, activeRainy, maxRainyBonusCount);
    }

    private void SpawnBatch(GameObject[] pool, List<GameObject> activeList, int maxCount)
    {
        if (pool == null || pool.Length == 0 || maxCount <= 0) return;

        // Nếu quá số lượng thì xoá bớt (FIFO: xoá cái spawn sớm nhất)
        while (activeList.Count > maxCount)
        {
            GameObject oldObj = activeList[0];
            activeList.RemoveAt(0);
            if (oldObj != null) Destroy(oldObj);
        }

        // Nếu ít hơn thì spawn thêm
        while (activeList.Count < maxCount)
        {
            var prefab = pool[Random.Range(0, pool.Length)];
            var pos = new Vector3(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y),
                0f
            );
            GameObject obj = Instantiate(prefab, pos, Quaternion.identity);
            activeList.Add(obj);
        }
    }

    public void ClearAll()
    {
        foreach (var obj in activeNormal) if (obj != null) Destroy(obj);
        foreach (var obj in activeRainy) if (obj != null) Destroy(obj);
        activeNormal.Clear();
        activeRainy.Clear();
    }

    // Giữ cho spawnAreaMin luôn <= spawnAreaMax
    private void OnValidate()
    {
        if (spawnAreaMin.x > spawnAreaMax.x) (spawnAreaMin.x, spawnAreaMax.x) = (spawnAreaMax.x, spawnAreaMin.x);
        if (spawnAreaMin.y > spawnAreaMax.y) (spawnAreaMin.y, spawnAreaMax.y) = (spawnAreaMax.y, spawnAreaMin.y);
    }

    // Vẽ Gizmos trong Scene View
    private void OnDrawGizmosSelected()
    {
        Vector2 size2D = spawnAreaMax - spawnAreaMin;
        Vector3 size = new Vector3(size2D.x, size2D.y, 0f);
        Vector3 center = new Vector3(
            (spawnAreaMin.x + spawnAreaMax.x) * 0.5f,
            (spawnAreaMin.y + spawnAreaMax.y) * 0.5f,
            0f
        );

        // Vẽ wireframe
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(center, size);

        // Vẽ vùng mờ để dễ nhìn
        Gizmos.color = new Color(1f, 1f, 0f, 0.1f);
        Gizmos.DrawCube(center, size);

        // Vẽ điểm góc
        Gizmos.color = Color.cyan;
        Gizmos.DrawSphere(new Vector3(spawnAreaMin.x, spawnAreaMin.y, 0f), 0.1f);
        Gizmos.DrawSphere(new Vector3(spawnAreaMax.x, spawnAreaMax.y, 0f), 0.1f);

#if UNITY_EDITOR
        // Gắn nhãn
        Handles.Label(center, $"Spawn Area\nMin {spawnAreaMin}\nMax {spawnAreaMax}");
#endif
    }
}
