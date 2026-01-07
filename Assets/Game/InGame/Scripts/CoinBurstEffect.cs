using UnityEngine;

public class CoinBurstEffect : MonoBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinAmount = 15;
    [SerializeField] private float forceMin = 5f;
    [SerializeField] private float forceMax = 10f;

    /// <summary>
    /// 指定数のコインをバラ撒く（上方向に噴水のように）
    /// </summary>
    public void DropCoins()
    {
        for (int i = 0; i < coinAmount; i++)
        {
            Vector3 spawnPos = transform.position;
            GameObject coin = Instantiate(coinPrefab, spawnPos, Quaternion.identity);

            Rigidbody2D rb = coin.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 forceDir = new Vector2(Random.Range(-1f, 1f), Random.Range(0.5f, 1.5f)).normalized;
                float power = Random.Range(forceMin, forceMax);
                rb.AddForce(forceDir * power, ForceMode2D.Impulse);
            }
        }
    }
}
