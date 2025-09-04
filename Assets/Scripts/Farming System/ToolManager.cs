using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class ToolManager : MonoBehaviour
{
    private Camera cam;

    [Header("Hạt giống mặc định khi trồng")]
    [SerializeField] private CropData defaultSeed;   // Hạt giống mặc định
    private CropData currentSeed;                     // Hạt giống đang chọn

    private void Awake()
    {
        cam = Camera.main;
        currentSeed = defaultSeed; // Khởi tạo seed mặc định
    }

    // ---------------- SỰ KIỆN INPUT ----------------

    public void OnUseTool(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            UseTool();
        }
    }

    public void OnPlantSeed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            PlantSeed();
        }
    }

    public void OnWater(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Water();
        }
    }

    public void OnPoint(InputAction.CallbackContext context)
    {
        Vector2 screenPos = context.ReadValue<Vector2>();
    }

    // ---------------- LOGIC DỤNG CỤ ----------------

    private void UseTool()
    {
        var tile = GetTargetSoilTile();
        if (tile != null)
        {
            tile.Till();
        }
    }

    private void PlantSeed()
    {
        var tile = GetTargetSoilTile();
        if (tile != null && tile.data.isTilled)
        {
            if (currentSeed != null)
            {
                tile.PlantCrop(currentSeed);
            }
        }
    }

    private void Water()
    {
        var tile = GetTargetSoilTile();
        if (tile != null)
        {
            tile.Water();
        }
    }

    // ---------------- LẤY TILE THEO CHUỘT ----------------
    private Vector2Int? lastGridPos; // Lưu vị trí lưới cuối cùng để debug

    private SoilTile GetTargetSoilTile()
    {
        if (CropManager.Instance.playerTransform == null || SoilManager.Instance.groundTilemap == null)
            return null;

        // Lấy player + hướng
        PlayerController pc = CropManager.Instance.playerTransform.GetComponentInParent<PlayerController>();
        Vector2 dir = pc != null ? pc.FacingDirection : Vector2.down;

        // Lấy cell hiện tại của player
        Vector3Int playerCell = SoilManager.Instance.groundTilemap.WorldToCell(CropManager.Instance.playerTransform.position);

        // Ô ngay trước mặt player
        Vector3Int targetCell = playerCell + new Vector3Int(Mathf.RoundToInt(dir.x), Mathf.RoundToInt(dir.y), 0);

        Vector2Int gridPos = new Vector2Int(targetCell.x, targetCell.y);

        return SoilManager.Instance.GetTile(gridPos);
    }


    private Vector2Int GetLastGridPos()
    {
        return lastGridPos ?? new Vector2Int(-1, -1); // Trả về (-1, -1) nếu chưa có
    }

    // Gán seed hiện tại từ hotbar/inventory
    public void SetCurrentSeed(CropData seed)
    {
        currentSeed = seed;
    }
}
