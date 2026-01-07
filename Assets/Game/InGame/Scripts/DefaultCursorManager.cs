using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DefaultCursorManager : MonoBehaviour
{
    [SerializeField] private RectTransform customCursor;
    [SerializeField] private Camera uiCamera; // ← Canvas に設定しているカメラ

    void Start()
    {
        Cursor.visible = false;
    }

    void Update()
    {
        Vector2 mousePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            customCursor.parent.GetComponent<RectTransform>(),
            Input.mousePosition,
            uiCamera, // ← ここが null ではなくカメラ
            out mousePos
        );

        customCursor.anchoredPosition = mousePos;
    }
}
