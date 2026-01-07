using UnityEngine;

public class NyoloController : MonoBehaviour
{
    // === 参照 ===
    private Rigidbody2D rb;
    private GameObject player;
    private Animator _an;
    [SerializeField] private GameObject honePrefab;
    [SerializeField] private float throwInterval = 3f;
    private float throwTimer = 0f;
    [SerializeField] private GameObject dizzyEffectPrefab;
    [SerializeField] private GameObject vanishEffectPrefab;
    private GameObject dizzyEffectInstance;

    // === ステータス ===
    private const int maxHp = 20;
    private int hp;

    // === 移動処理 ===
    private Vector2 playerPos;
    private Vector2 vec;

    [SerializeField] private float moveSpeed = 3.0f;

    // === ランダム移動の制御 ===
    private float interval = 1f;
    private float t;

    // === Dizzy（スタン）状態 ===
    private bool isDizzy = false;
    private float dizzyTimer = 0f;
    private const float dizzyDuration = 3f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.Find("Player");
        _an = GetComponent<Animator>();
        hp = maxHp;
    }

    private void Update()
    {
        if (isDizzy)
        {
            dizzyTimer += Time.deltaTime;
            if (dizzyTimer >= dizzyDuration)
            {
                if (dizzyEffectInstance != null)
                {
                    Destroy(dizzyEffectInstance);
                }
                // 本体を非表示にする
                SpriteRenderer sr = GetComponent<SpriteRenderer>();
                if (sr != null)
                    sr.enabled = false;

                // 消滅エフェクトを出す（vanishEffectPrefab は nullでないときのみ）
                if (vanishEffectPrefab != null)
                {
                    Instantiate(vanishEffectPrefab, transform.position, Quaternion.identity);
                    SoundManager.Instance.PlaySE(26); // SEを再生
                }

                // カウント減少
                EnemyManager.Instance.enemyCount--;

                // 最後に自分を削除（0.1秒後などでもOK）
                Destroy(gameObject, 0.1f);

                isDizzy = false; // 多重実行防止
            }
            return;
        }

        if (!GameManager.Instance.stop)
        {
            throwTimer += Time.deltaTime;

            float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);
            if (distanceToPlayer < 20f && throwTimer >= throwInterval)
            {
                ThrowHone();
                throwTimer = 0f;
            }

            rb.bodyType = RigidbodyType2D.Dynamic;

            Move();
            PlayerChaser();
            ChangeCharacterFront(1.5f);

            _an.SetBool("Walk", CheckMove());
            transform.Translate(vec * moveSpeed * Time.deltaTime);
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Static;
        }

        if (hp <= 0 || transform.position.y < -1000f)
        {
            Destroy(gameObject);
            EnemyManager.Instance.enemyCount--;
        }
    }

    private void Move()
    {
        t += Time.deltaTime;
        if (t > interval)
        {
            vec = (vec != Vector2.zero) ? Vector2.zero : new Vector2(Random.Range(-0.5f, 0.5f), 0f);
            interval = Random.Range(0.5f, 2f);
            t = 0f;
        }
    }

    private bool CheckMove()
    {
        return vec.x != 0;
    }

    private void ChangeCharacterFront(float scale)
    {
        if (vec.x > 0)
            transform.localScale = new Vector3(-scale, scale, scale);
        else if (vec.x < 0)
            transform.localScale = new Vector3(scale, scale, scale);
    }

    private void PlayerChaser()
    {
        playerPos = player.transform.position;
        const float detectionRange = 50f;
        const float chaseSpeed = 0.5f;

        int layerMask = ~(1 << 6);
        Vector2 direction = playerPos - (Vector2)transform.position;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, detectionRange, layerMask);
        if (hit && hit.collider.CompareTag("Player"))
        {
            float distX = playerPos.x - transform.position.x;
            if (Mathf.Abs(distX) < detectionRange)
            {
                vec.x = (distX < 0) ? -chaseSpeed : chaseSpeed;
                if (Mathf.Abs(distX) < 3f)
                    vec.x = 0;
            }
        }
    }

    private void ThrowHone()
    {
        if (honePrefab == null || player == null) return;

        Vector2 spawnPos = transform.position + Vector3.up * 0.5f;
        GameObject hone = Instantiate(honePrefab, spawnPos, Quaternion.identity);

        BoneController bone = hone.GetComponent<BoneController>();
        if (bone != null)
        {
            Vector2 dir = (player.transform.position - transform.position).normalized;
            bone.SetDirection(dir);
        }

        Collider2D myCol = GetComponent<Collider2D>();
        Collider2D honeCol = hone.GetComponent<Collider2D>();
        if (myCol != null && honeCol != null)
        {
            Physics2D.IgnoreCollision(myCol, honeCol, true);
            StartCoroutine(EnableCollisionLater(myCol, honeCol, 0.5f));
        }
        SoundManager.Instance.PlaySE(14);
        Debug.Log("[Nyolo] 骨を投げました");
    }

    private System.Collections.IEnumerator EnableCollisionLater(Collider2D col1, Collider2D col2, float delay)
    {
        yield return new WaitForSeconds(delay);
        Physics2D.IgnoreCollision(col1, col2, false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bone") && !isDizzy)
        {
            isDizzy = true;
            dizzyTimer = 0f;
            _an.SetTrigger("Dizzy");
            vec = Vector2.zero;

            // ノックバック
            Vector2 knockbackDir = (transform.position - other.transform.position).normalized;
            rb.AddForce(knockbackDir * 15f, ForceMode2D.Impulse);

            // スタン処理の途中で呼ぶ
            CoinBurstEffect burst = GetComponent<CoinBurstEffect>();
            if (burst != null)
            {
                burst.DropCoins();
            }

            // DizzyEffect表示（頭上に）
            if (dizzyEffectPrefab != null)
            {
                Vector3 offset = new Vector3(0f, 1.2f, 0f); // 頭上の高さ調整
                dizzyEffectInstance = Instantiate(dizzyEffectPrefab, transform.position + offset, Quaternion.identity);
                dizzyEffectInstance.transform.SetParent(this.transform); // Nyoloに追従させる
            }
            SoundManager.Instance.PlaySE(10);
            Debug.Log("[Nyolo] 骨に当たってノックバック＆スタン！");
        }

    }
}
