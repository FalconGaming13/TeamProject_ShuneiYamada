using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// インベントリ内のクリスタルアイテムをドラッグ操作できるようにするクラス。
/// UIイベントシステム（EventSystem）を利用して、
/// ドラッグ開始／ドラッグ中／ドロップ後の処理を制御する。
/// </summary>
public class DraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // =============================
    // 参照キャッシュ
    // =============================
    private Canvas canvas;                      // このUIが所属するCanvas
    private CanvasGroup canvasGroup;            // ドラッグ中のレイキャスト制御用
    private RectTransform crystalRectTransform; // 実際に動かす画像（子オブジェクト）
    private Transform originalParent;           // 元の親オブジェクト
    private int originalIndex;                  // 元の並び順（SiblingIndex）
    private Vector3 originalPosition;           // 元の座標を保持

    private Image crystalImage;                 // クリスタル画像（ドラッグ中のレイキャスト制御用）

    // =============================
    // 保持しているデータ
    // =============================
    public CrystalData Crystal { get; private set; } // このUIが表すクリスタルの実データ

    /// <summary>
    /// 外部（SceneControllerなど）からクリスタルデータを渡して設定する。
    /// </summary>
    public void SetData(CrystalData data)
    {
        Crystal = data;
        Debug.Log($"[DraggableItem] {data.crystalName} を保持しました");
    }

    /// <summary>
    /// 自身（UIオブジェクト）を破棄する。
    /// エサとしてドロップされた後などに呼ばれる。
    /// </summary>
    public void DestroySelf()
    {
        if (crystalRectTransform != null)
        {
            Destroy(crystalRectTransform.gameObject); // CrystalImageだけ削除
        }
    }

    // =========================================================
    // 初期化
    // =========================================================
    private void Awake()
    {
        // 親Canvasを検索（EventSystem座標変換用）
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();

        // 子オブジェクトから "CrystalImage" を検索してキャッシュ
        var crystal = transform.Find("CrystalImage");
        if (crystal != null)
        {
            crystalRectTransform = crystal.GetComponent<RectTransform>();
            crystalImage = crystal.GetComponent<Image>();
        }
        else
        {
            Debug.LogError("CrystalImage が見つかりません");
        }
    }

    // =========================================================
    // ドラッグ開始時（クリックして掴んだ瞬間）
    // =========================================================
    public void OnBeginDrag(PointerEventData eventData)
    {
        // 効果音再生
        SoundManager.Instance.PlaySE(2);

        if (crystalRectTransform == null) return;

        // UI演出用の「目の追従」モードをONにする
        EyeFollowMouseUI.SetDragging(true);

        // ドラッグ開始通知（情報ウィンドウなどに使う）
        CrystalInfoUI.Instance.StartDrag();

        // --- 現在の状態を保存 ---
        originalParent = crystalRectTransform.parent;
        originalIndex = transform.GetSiblingIndex();
        originalPosition = crystalRectTransform.position;

        // --- ドラッグ中はCanvas直下に移動（他UIの影響を受けないように） ---
        crystalRectTransform.SetParent(canvas.transform, true);

        // ドラッグ中は他UIのRaycastをブロックしないように
        canvasGroup.blocksRaycasts = false;

        // ドラッグ中は自身のImageをクリック不可に
        if (crystalImage != null)
            crystalImage.raycastTarget = false;

        // EventSystemに「このオブジェクトがドラッグ中である」ことを明示
        eventData.pointerDrag = this.gameObject;
    }

    // =========================================================
    // ドラッグ中（カーソルに追従して動かす）
    // =========================================================
    public void OnDrag(PointerEventData eventData)
    {
        if (crystalRectTransform == null) return;

        // --- マウス座標をCanvas内座標に変換して追従 ---
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform, // 基準：Canvas
            eventData.position,                // 現在のマウス座標
            eventData.pressEventCamera,        // イベント発生カメラ
            out pos
        );
        crystalRectTransform.localPosition = pos;
    }

    // =========================================================
    // ドラッグ終了時（マウスを離した瞬間）
    // =========================================================
    public void OnEndDrag(PointerEventData eventData)
    {
        if (crystalRectTransform == null) return;

        // 「目の追従」演出をOFF
        EyeFollowMouseUI.SetDragging(false);

        // 情報ウィンドウにドラッグ終了を通知
        CrystalInfoUI.Instance.EndDrag();

        // --- 親と位置を元に戻す ---
        crystalRectTransform.SetParent(originalParent, true);
        crystalRectTransform.position = originalPosition;
        transform.SetSiblingIndex(originalIndex);

        // Raycastを再び有効化（他UIと干渉可能に戻す）
        canvasGroup.blocksRaycasts = true;

        if (crystalImage != null)
            crystalImage.raycastTarget = true;
    }
}
