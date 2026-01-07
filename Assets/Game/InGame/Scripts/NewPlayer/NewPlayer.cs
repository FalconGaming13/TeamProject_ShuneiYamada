using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewPlayer : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        // マウス座標を取得（スクリーン座標からワールド座標へ変換する形式で取得）
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        if(Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(mousePosition, Vector2.zero);
            if(hit.collider != null)
            {
                Debug.Log("当たった" + hit.collider.gameObject.name);
            }
            else
            {
                Debug.Log("当たらなかった");
            }
        }

    }
}
