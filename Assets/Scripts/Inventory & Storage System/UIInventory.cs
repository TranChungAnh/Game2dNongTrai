using UnityEngine;
using UnityEngine.UI;

public class UIInventory : MonoBehaviour
{
    public GameObject slotPrefab;
    public Transform gridRoot;

    void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        foreach (Transform child in gridRoot) Destroy(child.gameObject);

        foreach (var slot in InventoryManager.Instance.playerInventory.slots)
        {
            var go = Instantiate(slotPrefab, gridRoot);
            var icon = go.transform.Find("Icon").GetComponent<Image>();
            var txt = go.transform.Find("Text").GetComponent<Text>();

            if (!slot.IsEmpty)
            {
                icon.sprite = slot.item.icon;
                icon.enabled = true;
                txt.text = slot.quantity.ToString();
            }
            else
            {
                icon.enabled = false;
                txt.text = "";
            }
        }
    }
}
