using UnityEngine;

/// <summary>
/// チュートリアルや情報画面などで、
/// 画像を順番に表示・切り替え・非表示にするクラス。
/// ボタンから呼び出して段階的に説明画像を表示できる。
/// </summary>
public class ShowInfo : MonoBehaviour
{
    [Header("表示する画像オブジェクト（順番に表示）")]
    [SerializeField] private GameObject infoImage1; // 1枚目の説明画像
    [SerializeField] private GameObject infoImage2; // 2枚目の説明画像

    private int displayStep = 0; // 0=非表示, 1=1枚目表示中, 2=2枚目表示中

    // =========================================================
    // 初期化処理
    // =========================================================
    private void Start()
    {
        // シーン開始時に全て非表示
        if (infoImage1 != null) infoImage1.SetActive(false);
        if (infoImage2 != null) infoImage2.SetActive(false);
    }

    // =========================================================
    // 最初のボタン操作で呼び出される
    // =========================================================
    /// <summary>
    /// 最初の情報画面を表示する（ボタンから呼ぶ想定）。
    /// </summary>
    public void Show()
    {
        displayStep = 1;

        if (infoImage1 != null) infoImage1.SetActive(true);
        if (infoImage2 != null) infoImage2.SetActive(false);
    }

    // =========================================================
    // 更新処理（クリック・キー入力による切り替え）
    // =========================================================
    private void Update()
    {
        // 1枚目表示中 → クリックまたはキー入力で2枚目に切り替え
        if (displayStep == 1 && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
        {
            if (infoImage1 != null) infoImage1.SetActive(false);
            if (infoImage2 != null) infoImage2.SetActive(true);
            displayStep = 2;
        }
        // 2枚目表示中 → クリックまたはキー入力で全て非表示に戻す
        else if (displayStep == 2 && (Input.anyKeyDown || Input.GetMouseButtonDown(0)))
        {
            if (infoImage2 != null) infoImage2.SetActive(false);
            displayStep = 0;
        }
    }
}
