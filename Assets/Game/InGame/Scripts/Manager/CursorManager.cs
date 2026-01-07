using UnityEngine;

/// <summary>
/// カスタムカーソルの位置をマウスに追従させるマネージャー
/// </summary>
public class CursorManager : MonoBehaviour
{
    [Header("表示するカーソルオブジェクト")]
    public GameObject cursorObject;

    private Canvas canvas;
    private RectTransform canvasRect;

    void Start()
    {
        // Canvasの取得
        canvas = GameObject.Find("Canvas_Popup")?.GetComponent<Canvas>();
        if (canvas == null)
        {
            Debug.LogError("Canvasが見つかりません。名前が 'Canvas' であることを確認してください。");
            enabled = false;
            return;
        }

        canvasRect = canvas.GetComponent<RectTransform>();

    }

    void Update()
    {
        // デフォルトのマウスカーソルを非表示にする
        Cursor.visible = false;

        if (cursorObject == null || canvas == null) return;

        // カーソルオブジェクトをマウスに追従させる
        cursorObject.transform.localPosition = GetMousePositionInCanvas();
    }

    /// <summary>
    /// マウスのスクリーン座標をCanvas内のローカル座標に変換して返す
    /// </summary>
    Vector2 GetMousePositionInCanvas()
    {
        Vector2 localPos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, Input.mousePosition, canvas.worldCamera, out localPos);
        return localPos;
    }
}
