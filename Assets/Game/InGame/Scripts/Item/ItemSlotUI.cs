using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private GameObject highLightObj;


    public void SetItem(int count)
    {
        if (count > 0)
        {
            countText.text = count.ToString();
        }
        else
        {
            countText.text = "0";
        }
    }

    public void SetHighlight(bool isActive)
    {
        highLightObj.SetActive(isActive);
    }

}
