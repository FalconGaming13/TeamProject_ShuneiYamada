using UnityEngine;
using TMPro;

public class ItemDescriptionPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI descriptionText;

    public void SetDescription(ItemData item)
    {
        itemNameText.text = item.itemName;
        descriptionText.text = item.description;
    }
}
