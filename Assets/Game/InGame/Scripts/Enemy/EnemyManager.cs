using UnityEngine;

/// <summary>
/// 敵の出現と管理を行うマネージャークラス（シングルトン）
/// </summary>
public class EnemyManager : SingletonMonoBehaviour<EnemyManager>
{
    private GameObject player;

    [Header("敵のプレハブ")]
    public GameObject bat;
    public GameObject snail;
    public GameObject nyolo;
    public GameObject mole;

    [SerializeField] private int maxEnemyTypeCount = 4;

    [Header("現在の敵数")]
    public int enemyCount;

    private const int maxEnemy = 10;
    private Vector2 playerPos;

    private const float interval = 1f;
    private float timer;

    void Start()
    {
        player = GameObject.Find("Player");
        enemyCount = 0;
        timer = 0f;
    }

    void Update()
    {
        if (GameManager.Instance.stop) return;

        playerPos = player.transform.position;
        timer += Time.deltaTime;

        if (timer >= interval)
        {
            TrySpawnEnemy();
            timer = 0f;
        }
    }

    /// <summary>
    /// 敵をスポーンさせる処理
    /// </summary>
    void TrySpawnEnemy()
    {
        if (enemyCount >= maxEnemy || playerPos.y >= 20f) return;

        Vector2 spawnPos = new Vector2(GetRandomSpawnX(), playerPos.y);

        int type = Random.Range(0, maxEnemyTypeCount);
        GameObject prefabToSpawn = null;

        switch (type)
        {
            case 0: prefabToSpawn = bat; break;
            case 1: prefabToSpawn = snail; break;
            case 2: prefabToSpawn = nyolo; break;
            case 3: prefabToSpawn = mole; break;
        }

        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);
            enemyCount++;
            //// インスタンス化したオブジェクトの名前とスケールを表示
            //Debug.Log($"Spawned {prefabToSpawn.name} at {spawnPos}, Scale: {prefabToSpawn.transform.localScale}");
        }
    }

    /// <summary>
    /// ランダムなX座標を生成（プレイヤーの周囲）
    /// </summary>
    float GetRandomSpawnX()
    {
        float offset = Random.Range(30f, 50f);
        if (Random.value < 0.5f) offset *= -1f;
        return playerPos.x + offset;
    }
}