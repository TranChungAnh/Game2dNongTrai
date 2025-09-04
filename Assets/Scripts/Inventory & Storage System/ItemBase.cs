using UnityEngine;

[CreateAssetMenu(menuName = "FarmGame/Item")]
public class ItemBase : ScriptableObject
{
    [Header("Thông tin chung")]
    public string itemName;
    public Sprite icon;
}
