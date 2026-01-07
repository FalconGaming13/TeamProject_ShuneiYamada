using System.Collections;
using UnityEngine;

/// <summary>
/// Mole用：攻撃準備中にワイヤーが当たるとスタンする
/// </summary>
public class MoleCatchToWire : EnemyCatchToWire
{
    public override FightState CurrentFightState => (isAttackWindow || isStunned) ? FightState.Fight : FightState.None;

    private bool isAttackWindow = false;
    private bool isStunned = false;
    private float stunTimer = 0f;
    private new const float STUN_DURATION = 5.0f;
    [SerializeField] private GameObject dizzyEffectPrefab;
    [SerializeField] private GameObject exclamationMark;
    [SerializeField] private GameObject vanishEffectPrefab;
    private Animator _an;

    private Rigidbody2D rb;

    protected override void Start()
    {
        if (exclamationMark != null)
            exclamationMark.SetActive(false);
        base.Start();
        rb = GetComponent<Rigidbody2D>();
        _an = GetComponent<Animator>();
    }

    public void StartAttackWindow()
    {
        if (!isStunned)
        {
            SoundManager.Instance.PlaySE(16);
            isAttackWindow = true;
            Debug.Log("[Mole] 攻撃準備中（ワイヤー受け付け状態）");
            if (exclamationMark != null)
                exclamationMark.SetActive(true);
        }
    }

    public void EndAttackWindow()
    {
        if (isAttackWindow)
        {
            isAttackWindow = false;
            Debug.Log("[Mole] 攻撃ウィンドウ終了（もう捕まらない）");
            if (exclamationMark != null)
                exclamationMark.SetActive(false);
        }
    }


    public override void OnWireCaught()
    {

        // 既にスタン中なら再接続を拒否
        if (isStunned)
        {
            Debug.Log("[Mole] スタン中のため、再キャッチ拒否");
            // ワイヤー解除
            WireController wc = FindObjectOfType<WireController>();
            if (wc != null) wc.BreakWire();
            return;
        }
        if (isAttackWindow && !isStunned)
        {
            isStunned = true;
            isAttackWindow = false;
            SoundManager.Instance.PlaySE(10);
            Debug.Log("[Mole] ワイヤーが当たりスタン！");

            // スタン処理の途中で呼ぶ
            CoinBurstEffect burst = GetComponent<CoinBurstEffect>();
            if (burst != null)
            {
                burst.DropCoins();
            }

            // スタン演出処理
            _an.SetTrigger("Dizzy");

            // エフェクトを頭上に出す
            if (dizzyEffectPrefab != null)
            {
                Vector3 offset = new Vector3(0, 2.0f, 0); // 少し上に出す
                Instantiate(dizzyEffectPrefab, transform.position + offset, Quaternion.identity, transform);
            }

            // ノックバック処理
            Vector2 playerPos = GameObject.Find("Player").transform.position;
            Vector2 direction = ((Vector2)transform.position - playerPos).normalized;
            float knockbackPower = 10f;
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.AddForce(direction * knockbackPower, ForceMode2D.Impulse);

            // ワイヤー解除
            WireController wc = FindObjectOfType<WireController>();
            if (wc != null) wc.BreakWire();

            // スタン演出の3秒後に消滅処理を実行
            StartCoroutine(DelayedDeath(3.0f)); // ← 3秒後に煙を出して消す
        }
    }

    private IEnumerator DelayedDeath(float delay)
    {
        yield return new WaitForSeconds(delay);

        // ① スプライト非表示
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.enabled = false;

        // ② パーティクル再生
        if (vanishEffectPrefab != null)
        {
            Instantiate(vanishEffectPrefab, transform.position, Quaternion.identity);
        }

        // ③ SE再生
        SoundManager.Instance.PlaySE(26);

        // ④ カウント減らす
        EnemyManager.Instance.enemyCount--;

        // ⑤ 遅れてDestroy（少し余韻を確保）
        Destroy(gameObject, 0.1f);
    }


    protected override void Update()
    {
        base.Update();

        if (isStunned)
        {
            if (exclamationMark != null)
                exclamationMark.SetActive(false);
            stunTimer += Time.deltaTime;
            if (stunTimer >= STUN_DURATION)
            {
                isStunned = false;
                stunTimer = 0f;
                Debug.Log("[Mole] スタン終了！");
            }
        }
    }

    public bool IsStunned()
    {
        return isStunned;
    }
}
