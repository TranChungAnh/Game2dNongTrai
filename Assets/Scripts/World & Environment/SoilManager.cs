using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SoilManager : MonoBehaviour
{
    public static SoilManager Instance { get; private set; }

    [Header("Độ ẩm môi trường (0 = khô, 1 = ẩm)")]
    [Range(0f, 1f)] public SoilTileData soildata ;
    public delegate void MoistureEvent(float newMoisture);
    public event MoistureEvent OnMoistureChanged;

    [Header("Cấu hình grid đất")]
    public Tilemap groundTilemap; // Tham chiếu đến Tilemap chứa lưới đất

    // quản lý tất cả SoilTile
    public Dictionary<Vector2Int, SoilTile> tiles = new();
    [Header("Tiles thay đổi trạng thái đất")]
    public TileBase normalSoilTile;
    public TileBase tilledSoildTile;
    public TileBase wateredSoilTile;


    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    private void Start()
    {
        ClampAndNotify();
        GenerateTiles();
    }
    private void Update()
    {
        float dt = Time.deltaTime;
        foreach (var tile in tiles.Values)
        {
            tile.UpdateMoisture(dt);
        }
    }

    private void GenerateTiles()
    {
        if (groundTilemap == null)
        {
            Debug.LogError("Ground Tilemap chưa được gán trong Inspector!");
            return;
        }

        // Lấy tất cả các ô trong Tilemap
        BoundsInt bounds = groundTilemap.cellBounds;
        TileBase[] allTiles = groundTilemap.GetTilesBlock(bounds);

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int tilePosition = new Vector3Int(x, y, 0);
                TileBase tile = groundTilemap.GetTile(tilePosition);

                if (tile != null) // Chỉ xử lý ô có tile
                {
                    Vector2Int pos = new Vector2Int(x, y);
                    // Kiểm tra xem đã có SoilTile tại vị trí này chưa
                    if (!tiles.ContainsKey(pos))
                    {
                        // Tạo instance SoilTile trực tiếp
                        SoilTile tileInstance = new SoilTile(pos);
                        tiles[pos] = tileInstance;
                    }
                }
            }
        }
    }

    // ==== MOISTURE (yếu tố môi trường) ====
    public void AddMoisture(float delta)
    {
        soildata.moisture = Mathf.Clamp01(soildata.moisture + delta);
        OnMoistureChanged?.Invoke(soildata.moisture);
    }

    private void ClampAndNotify()
    {
        soildata.moisture = Mathf.Clamp01(soildata.moisture);
        OnMoistureChanged?.Invoke(soildata.moisture);
    }

    // ==== TILE ====
    public SoilTile GetTile(Vector2Int pos)
    {
        return tiles.ContainsKey(pos) ? tiles[pos] : null;
    }

    public void WaterTile(Vector2Int pos)
    {
        if (tiles.TryGetValue(pos, out var tile))
        {
            tile.Water();
            Debug.Log($"Đã tưới ô {pos}");
        }
    }

    // ==== CHUYỂN NGÀY ====
    public void NewDay()
    {
        foreach (var tile in tiles.Values)
        {
            tile.NewDay();
        }

        // độ ẩm môi trường giảm theo ngày (mô phỏng khô hạn)
        AddMoisture(Time.deltaTime);
    }
    public void SetTileVisual(Vector2Int pos,bool isTilled, bool isWatered)
    {
        if (groundTilemap == null) return;
        Vector3Int tilePos = new Vector3Int(pos.x, pos.y, 0);
        if(isWatered && wateredSoilTile != null)
        {
            groundTilemap.SetTile(tilePos, wateredSoilTile);
        }
        else if(isTilled && tilledSoildTile != null)
        {
        groundTilemap.SetTile(tilePos, tilledSoildTile);
        }
        else if (normalSoilTile != null)
        {
            groundTilemap.SetTile(tilePos, normalSoilTile);
        }
        
    }
}