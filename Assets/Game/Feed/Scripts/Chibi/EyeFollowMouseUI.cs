using UnityEngine;

/// <summary>
/// チビの目（eye）をマウス位置に追従させるUI演出制御クラス。
/// ドラッグ中のみ目がマウス方向を追いかけ、
/// 通常時はデフォルト位置に戻る。
/// </summary>
public class EyeFollowMouseUI : MonoBehaviour
{
    [Header("参照設定")]
    [SerializeField] private RectTransform eye;        // 目のUIパーツ（動かす対象）
    [SerializeField] private RectTransform feedChibi;  // 目の動く範囲の基準（親RectTransform）
    [SerializeField] private Vector2 minRange = new Vector2(-74, 40);   // 移動制限の最小値（左下）
    [SerializeField] private Vector2 maxRange = new Vector2(74, 90);    // 移動制限の最大値（右上）
    [SerializeField] private Vector2 defaultPosition = new Vector2(2, 61.3f); // 通常時の目の初期位置

    private Canvas canvas;                   // 座標変換に使うCanvas参照
    private static bool isDragging = false;  // ドラッグ中かどうか（全体で共有）

    // =========================================================
    // 初期化処理
    // =========================================================
    private void Start()
    {
        canvas = GetComponentInParent<Canvas>();

        // シーン開始時は目をデフォルト位置に配置
        eye.anchoredPosition = defaultPosition;
    }

    // =========================================================
    // 毎フレーム更新処理
    // =========================================================
    private void Update()
    {
        // ドラッグしていない間は目をリセット
        if (!isDragging)
        {
            eye.anchoredPosition = defaultPosition;
            return;
        }

        // --- ドラッグ中：マウス位置を取得して目を動かす ---
        Vector2 localMousePos;

        // マウスのスクリーン座標 → feedChibi内のローカル座標に変換
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            feedChibi,
            Input.mousePosition,
            canvas.worldCamera,
            out localMousePos
        );

        // 範囲制限をかけて目が飛び出さないようにする
        float x = Mathf.Clamp(localMousePos.x, minRange.x, maxRange.x);
        float y = Mathf.Clamp(localMousePos.y, minRange.y, maxRange.y);

        // 目の位置を更新
        eye.anchoredPosition = new Vector2(x, y);
    }

    // =========================================================
    // 外部からドラッグ状態を制御する関数
    // =========================================================
    /// <summary>
    /// ドラッグ状態を外部（例：DraggableItem）から設定する。
    /// true → ドラッグ中（マウス追従ON）
    /// false → 通常状態（目を元の位置に戻す）
    /// </summary>
    public static void SetDragging(bool dragging)
    {
        isDragging = dragging;
    }
}
