using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 10;
    [SerializeField] private PlayerWallet playerWallet;
    [SerializeField] private float attractRange = 3f;  // 吸引を始める距離
    [SerializeField] private float attractSpeed = 8f;  // 吸引スピード
    [SerializeField] private float lifetime = 10f; // 自動削除までの時間


    private Transform playerTransform;
    private bool isAttracting = false;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        // 一定時間後に自動で消える処理
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (playerTransform == null) return;

        float distance = Vector2.Distance(transform.position, playerTransform.position);

        if (distance <= attractRange)
        {
            isAttracting = true;
        }

        if (isAttracting)
        {
            // プレイヤー方向にスーッと移動
            Vector2 dir = (playerTransform.position - transform.position).normalized;
            transform.position += (Vector3)(dir * attractSpeed * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (playerWallet != null)
            {
                playerWallet.Add(value);
            }

            SoundManager.Instance.PlaySE(25); // SE（チャリン）など
            Destroy(gameObject);
        }
    }
}
