using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemPurchaseButton : MonoBehaviour,IPointerEnterHandler
{
    public ItemData itemData;            // このボタンが対応するアイテム
    public ItemPouch playerPouch;        // 所持品（インスペクタで設定）
    public PlayerWallet playerWallet;    // 所持通貨（次ステップで作る）

    [SerializeField] private Button purchaseButton;

    public ItemDescriptionPanel descriptionPanel;

    [SerializeField] private TextMeshProUGUI ownedCountText;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (descriptionPanel != null)
        {
            descriptionPanel.SetDescription(itemData);
        }
    }

    private void Start()
    {
        purchaseButton.onClick.AddListener(OnPurchase);
        UpdateOwnedCount();
    }

    private void OnPurchase()
    {
        if (playerWallet.money >= itemData.price)
        {
            bool success = playerPouch.AddItem(itemData);
            if (success)
            {
                playerWallet.money -= itemData.price;
                SoundManager.Instance.PlaySE(24); // 購入音
                Debug.Log($"{itemData.itemName} を購入しました！");
                UpdateOwnedCount();
            }
            else
            {
                SoundManager.Instance.PlaySE(23); // 上限に達した音（共有でもOK）
                Debug.Log($"{itemData.itemName} はこれ以上購入できません！");
            }
        }
        else
        {
            SoundManager.Instance.PlaySE(23); // お金が足りない音
            Debug.Log("お金が足りません！");
        }
    }

    private void UpdateOwnedCount()
    {
        int count = 0;
        var item = playerPouch.items.Find(i => i.itemData == itemData);
        if (item != null) count = item.count;

        ownedCountText.text = $"{count}コ";
    }
}
