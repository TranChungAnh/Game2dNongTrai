using UnityEngine;
using static UnityEditor.Progress;

[CreateAssetMenu(fileName = "NewCrop", menuName = "Farming/Crop Data")]
public class CropData : ScriptableObject
{
    [Header("Thông tin cơ bản")]
    public string cropName;

    [Header("Prefab hiển thị ngoài ruộng")]
    public GameObject prefab;   // prefab của cây trồng (stage 0)

    [Header("Sprite tăng trưởng")]
    public Sprite[] growthSprites;     // sprite theo stage
    public int[] growthDays;           // số ngày cho mỗi stage

    [Header("Điều kiện phát triển")]
    public Season[] growSeasons;       // mùa trồng hợp lệ
    public bool needsWater = true;

    [Header("Thu hoạch")]
    public Item harvestItem;
    public int harvestAmount = 1;
    public bool regrowAfterHarvest = false; // tái sinh (vd: cà chua)
}
