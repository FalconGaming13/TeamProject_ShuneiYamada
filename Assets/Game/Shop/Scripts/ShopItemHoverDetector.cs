using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopItemHoverDetector : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image BoneImage;                     // ①の商品画像
    [SerializeField] private Sprite[] possibleImages;             // ランダムに切り替える画像
    [TextArea]
    [SerializeField] private string[] messages;                   // 各画像に対応するセリフ
    [SerializeField] private GameObject commentBubble;            // 吹き出し（②）
    [SerializeField] private TextMeshProUGUI commentText;         // 吹き出し内のテキスト

    private int currentIndex = -1;

    public void OnPointerEnter(PointerEventData eventData)
    {
        // ランダムで画像を選択
        currentIndex = Random.Range(0, possibleImages.Length);
        BoneImage.sprite = possibleImages[currentIndex];

        // 対応するセリフを表示
        if (currentIndex >= 0 && currentIndex < messages.Length)
        {
            commentText.text = messages[currentIndex];
        }
        else
        {
            commentText.text = "No message found.";
        }

        commentBubble.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        commentBubble.SetActive(false);
    }
}
