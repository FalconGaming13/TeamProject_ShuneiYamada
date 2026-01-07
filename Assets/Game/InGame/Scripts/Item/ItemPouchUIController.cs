using UnityEngine;

public class ItemPouchUIController : MonoBehaviour
{
    [Header("アイテムポーチデータ")]
    [SerializeField] private ItemPouch itemPouch;

    [Header("スロットUI（順番に並べる）")]
    [SerializeField] private ItemSlotUI[] slotUIs;

    [Header("選択可能なアイテム（スロットと順番を対応させる）")]
    [SerializeField] private ItemData[] selectableItems;

    private int selectedIndex = 0;

    void Start()
    {
        RefreshUI();
        UpdateHighlight();
    }

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            selectedIndex = (selectedIndex - 1 + selectableItems.Length) % selectableItems.Length;
            UpdateHighlight();
        }
        else if (scroll < 0f)
        {
            selectedIndex = (selectedIndex + 1) % selectableItems.Length;
            UpdateHighlight();
        }
    }

    public void RefreshUI()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            int count = itemPouch.GetCount(selectableItems[i]);
            slotUIs[i].SetItem(count);
        }
    }

    private void UpdateHighlight()
    {
        for (int i = 0; i < slotUIs.Length; i++)
        {
            slotUIs[i].SetHighlight(i == selectedIndex);
        }
    }

    // プレイヤーが使用する用
    public ItemData GetSelectedItem()
    {
        return selectableItems[selectedIndex];
    }
}
