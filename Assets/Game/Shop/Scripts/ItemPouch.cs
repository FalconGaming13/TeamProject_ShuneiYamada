using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemPouch", menuName = "Inventory/Create Item Pouch")]
public class ItemPouch : ScriptableObject
{
    public List<InventoryItem> items = new List<InventoryItem>();

    public bool AddItem(ItemData item)
    {
        var existing = items.Find(i => i.itemData == item);
        if (existing != null)
        {
            if (existing.count < item.maxCount)
            {
                existing.count++;
                return true;
            }
            else
            {
                Debug.Log($"{item.name} は最大数に達しています。");
                return false;
            }
        }
        else
        {
            items.Add(new InventoryItem { itemData = item, count = 1 });
            return true;
        }
    }

    public bool UseItem(ItemData item)
    {
        var existing = items.Find(i => i.itemData == item);
        if (existing != null && existing.count > 0)
        {
            existing.count--;
            return true;
        }
        return false;
    }

    public int GetCount(ItemData item)
    {
        var existing = items.Find(i => i.itemData == item);
        return existing != null ? existing.count : 0;
    }

}
