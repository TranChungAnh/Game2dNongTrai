using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

[System.Serializable]
public class CropConfig
{
    public string cropName;

    [Tooltip("Ngày để trưởng thành (đếm ngày game)")]
    public int growthDays = 5;

    [Tooltip("Mùa phù hợp")]
    public Season growSeason = Season.Spring;

    [Range(0f, 1f)] public float requiredMoisture = 0.3f;

    [Tooltip("Prefab cho từng giai đoạn (0 = hạt, 1 = cây non, 2 = trung, ... cuối cùng = trưởng thành)")]
    public GameObject[] stagePrefabs;
}

[System.Serializable]
public class CropInstance
{
    public CropConfig config;
    public int plantedAbsDay;
    public Transform root;
    public int currentStage = 0;
    public int daysPassed;

    public int DaysPassed(int todayAbsDay) => todayAbsDay - plantedAbsDay;
}

public class CropManager : MonoBehaviour
{
    public static CropManager Instance { get; private set; }

    [Header("Catalog")]
    public List<CropConfig> cropCatalog = new();

    [Header("Parent của tất cả crop trong Scene")]
    public Transform cropParent;

    [Header("Player Reference")]
    public Transform playerTransform; // kéo Player vào Inspector

    [Header("Tilemap đất")]
    public Tilemap groundTilemap; // 👈 kéo Tilemap Ground vào Inspector

    private List<CropInstance> activeCrops = new();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public Transform PlantCrop(Vector3 worldPos, string cropName)
    {
        var cfg = cropCatalog.Find(c => c.cropName == cropName);
        if (cfg == null)
        {
            Debug.LogWarning($"⚠️ Cây trồng '{cropName}' không tồn tại trong danh mục!");
            return null;
        }

        Transform root = new GameObject($"Crop_{cropName}").transform;
        root.position = worldPos;
        if (cropParent != null)
            root.parent = cropParent;

        // Spawn stage đầu tiên
        if (cfg.stagePrefabs != null && cfg.stagePrefabs.Length > 0)
            Instantiate(cfg.stagePrefabs[0], root);

        var inst = new CropInstance
        {
            config = cfg,
            plantedAbsDay = TimeManager.Instance.GetAbsoluteDay(),
            root = root,
            currentStage = 0,
            daysPassed = 0
        };

        activeCrops.Add(inst);

        return root;
    }

    public Transform PlantCropInFrontOfPlayer(string cropName, float distance = 1f)
    {
        if (playerTransform == null || groundTilemap == null) return null;

        PlayerController pc = playerTransform.GetComponentInParent<PlayerController>();
        Vector2 dir = pc != null ? pc.FacingDirection : Vector2.down;

        // Lấy cell hiện tại của player
        Vector3Int playerCell = groundTilemap.WorldToCell(playerTransform.position);

        // Ô ngay trước mặt player
        Vector3Int targetCell = playerCell + new Vector3Int(Mathf.RoundToInt(dir.x), Mathf.RoundToInt(dir.y), 0);

        // Tâm ô tile
        Vector3 cellCenter = groundTilemap.GetCellCenterWorld(targetCell);

        Debug.Log($"[Plant] Facing = {dir}, playerCell = {playerCell}, targetCell = {targetCell}");

        return PlantCrop(cellCenter, cropName);
    }



    public void TickGrowthDaily()
    {
        int today = TimeManager.Instance.GetAbsoluteDay();
        Season curSeason = SeasonManager.Instance.CurrentSeason;
        float soil = SoilManager.Instance.soildata.moisture;

        for (int i = 0; i < activeCrops.Count; i++)
        {
            var ci = activeCrops[i];
            ci.daysPassed = ci.DaysPassed(today);

            bool seasonOK = (curSeason == ci.config.growSeason);
            bool moistureOK = (soil >= ci.config.requiredMoisture);

            if (!seasonOK || !moistureOK) continue;

            int stageCount = ci.config.stagePrefabs.Length;
            if (stageCount <= 1) continue;

            int newStage = Mathf.Min(ci.daysPassed * stageCount / ci.config.growthDays, stageCount - 1);

            if (newStage != ci.currentStage)
                UpdateStage(ci, newStage);
        }
    }

    private void UpdateStage(CropInstance ci, int newStage)
    {
        foreach (Transform child in ci.root)
            Destroy(child.gameObject);

        if (ci.config.stagePrefabs[newStage] != null)
            Instantiate(ci.config.stagePrefabs[newStage], ci.root);

        ci.currentStage = newStage;
    }
}
