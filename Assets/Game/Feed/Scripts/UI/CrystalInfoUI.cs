using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// クリスタルの詳細情報（説明文）を表示するUI管理クラス。
/// Singletonとして動作し、他のクラス（HoverInfoなど）から直接アクセスできる。
/// </summary>
public class CrystalInfoUI : MonoBehaviour
{
    public static CrystalInfoUI Instance; // シングルトンインスタンス

    [Header("UI参照")]
    [SerializeField] private TMP_Text descriptionText; // クリスタルの説明テキスト表示領域

    private bool isDragging = false; // ドラッグ中フラグ（ホバー非表示を防止するため）

    // =========================================================
    // シングルトン初期化
    // =========================================================
    private void Awake()
    {
        Instance = this;
    }

    // =========================================================
    // ドラッグ状態制御（DraggableItemから呼ばれる）
    // =========================================================
    /// <summary>
    /// ドラッグ開始時に呼ばれる。
    /// ドラッグ中はツールチップを非表示にしないよう制御。
    /// </summary>
    public void StartDrag()
    {
        isDragging = true;
    }

    /// <summary>
    /// ドラッグ終了時に呼ばれる。
    /// 再びツールチップの非表示を許可。
    /// </summary>
    public void EndDrag()
    {
        isDragging = false;
    }

    // =========================================================
    // 情報表示
    // =========================================================
    /// <summary>
    /// 指定されたクリスタルの説明文をUIに表示する。
    /// </summary>
    /// <param name="crystal">表示対象のクリスタルデータ</param>
    public void ShowInfo(CrystalData crystal)
    {
        descriptionText.text = crystal.description;
    }

    // =========================================================
    // 情報非表示
    // =========================================================
    /// <summary>
    /// 情報ウィンドウを非表示にする。
    /// ただし、ドラッグ中は表示を維持する。
    /// </summary>
    public void HideInfo()
    {
        if (isDragging) return; // ドラッグ中は閉じない
        descriptionText.text = string.Empty; // テキストクリア
    }
}
