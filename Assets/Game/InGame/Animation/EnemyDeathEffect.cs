using UnityEngine;

public class EnemyDeathEffect : MonoBehaviour
{
    [SerializeField] private GameObject vanishEffectPrefab;
    [SerializeField] private float destroyDelay = 0.1f;

    private bool hasPlayed = false;

    /// <summary>
    /// 外部から呼び出して死亡エフェクト＆削除処理を開始する
    /// </summary>
    public void Play()
    {
        if (hasPlayed) return;
        hasPlayed = true;
        // パーティクル再生
        if (vanishEffectPrefab != null)
        {
            Instantiate(vanishEffectPrefab, transform.position, Quaternion.identity);
        }

        // 本体を削除
        Destroy(gameObject, destroyDelay);
    }
}
