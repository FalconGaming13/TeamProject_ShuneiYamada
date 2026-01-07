using UnityEngine;
using TMPro;

public class ShopCommentDispley : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI commentText;
    [TextArea]
    [SerializeField] private string[] messages;

    void OnEnable()
    {
        if (messages.Length > 0)
        {
            int rand = Random.Range(0, messages.Length);
            commentText.text = messages[rand];
        }
    }
}
