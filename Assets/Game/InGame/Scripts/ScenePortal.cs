using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScenePortal : MonoBehaviour
{
    // ヘッダーを作る
    [Header("キーの割り当て＆シーン名の登録")]
    [SerializeField] private GameObject fKey;
    [SerializeField] private string sceneName;
    private GameObject player;
    private bool isPlayerInRange;

    private void Start()
    {
        fKey.SetActive(false);
        player = GameObject.Find("Player");
        isPlayerInRange = false;
    }

    private void Update()
    {
        Vector2 playerPos = player.transform.position;

        //if (this.transform.position.x - 10 < playerPos.x && playerPos.x < this.transform.position.x + 10 &&
        //    this.transform.position.y - 10 < playerPos.y && playerPos.y < this.transform.position.y + 10)
            if (Input.GetKeyDown(KeyCode.F) && isPlayerInRange)
        {
            Debug.Log("[ScenePortal] Fキーが押されました");
            FadeAnimationSceneManager.Instance.LoadScene(sceneName, 1);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            fKey.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            fKey.SetActive(false);
        }
    }
}
