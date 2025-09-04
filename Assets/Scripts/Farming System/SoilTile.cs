using UnityEngine;

[System.Serializable]
public class SoilTile 
{
    public SoilTileData data;

    public SoilTile(Vector2Int pos)
    {
        data = new SoilTileData { position = pos };
    }

    /// Cày đất
    public void Till()
    {
        if (!data.isTilled)
        {
        data.isTilled = true;
            SoilManager.Instance.SetTileVisual(data.position, true,data.isWatered);
        }
    }

    /// Trồng cây trên đất đã cày
    public void PlantCrop(CropData crop)
    {
        if (!data.isTilled || !string.IsNullOrEmpty(data.plantedCropName))
            return;

        // Lưu tên cây vào đất
        data.plantedCropName = crop.cropName;

        // Gọi CropManager để sinh cây ngoài scene
        CropManager.Instance.PlantCropInFrontOfPlayer(crop.cropName);
    }


    public void Water()
    {
        // chỉ cho tưới nếu đã cuốc đất
        if (!data.isTilled)
            return;

        if (data.moisture < 1f)
        {
            data.isWatered = true;
            data.moisture = Mathf.Clamp01(data.moisture + 0.5f); // tăng 50% mỗi lần tưới
            SoilManager.Instance.SetTileVisual(data.position, data.isTilled, data.isWatered);
        }
    }

    public void UpdateMoisture(float deltaTime)
    {
        if (data.moisture > 0f)
        {
            data.moisture = Mathf.Max(0f, data.moisture - deltaTime * 0.05f);
            // tốc độ khô, bạn có thể chỉnh hệ số 0.05f

            bool wasWatered = data.isWatered;
            data.isWatered = data.moisture > 0f;

            // nếu trạng thái đổi (từ có nước sang hết nước) thì cập nhật visual
            if (wasWatered && !data.isWatered)
            {
                SoilManager.Instance.SetTileVisual(data.position, data.isTilled, data.isWatered);
            }
        }
    }
    /// Qua ngày mới
    public void NewDay()
    {
        data.isWatered = false;
        data.isWatered = data.moisture > 0f;
        data.fertility = Mathf.Max(0f, data.fertility - 0.01f);

    }

    /// Kiểm tra ô đất có cây không
    public bool HasCrop()
    {
        return !string.IsNullOrEmpty(data.plantedCropName);
    }

    /// Xóa cây (khi thu hoạch)
    public void ClearCrop()
    {
        data.plantedCropName = null;
    }
}
