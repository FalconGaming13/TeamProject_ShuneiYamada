using UnityEngine;

public class ShowControlInfo : MonoBehaviour
{
    [Header("順番に表示する画像")]
    [SerializeField] private GameObject[] infoImages = new GameObject[4];

    private int displayStep = 0;

    // ボタンから呼び出して1枚目を表示
    public void Show()
    {
        displayStep = 1;
        ShowStep(displayStep);
    }

    void Update()
    {
        if (displayStep > 0 && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
        {
            HideAll(); // 前の画像を非表示
            displayStep++;

            if (displayStep <= infoImages.Length)
            {
                ShowStep(displayStep);
            }
            else
            {
                displayStep = 0; // 終了
            }
        }
    }

    private void ShowStep(int step)
    {
        if (step - 1 < infoImages.Length && infoImages[step - 1] != null)
        {
            infoImages[step - 1].SetActive(true);
        }
    }

    private void HideAll()
    {
        foreach (var image in infoImages)
        {
            if (image != null)
                image.SetActive(false);
        }
    }
}
