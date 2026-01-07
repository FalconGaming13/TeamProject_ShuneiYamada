using UnityEngine;

/// <summary>
/// Snail用：ワイヤーで縛って左クリックで投げられる敵
/// </summary>
public class SnailCatchToWire : EnemyCatchToWire
{
    private Rigidbody2D rb;

    private bool isCaught = false;
    private bool isTied = false;
    private bool isThrown = false;

    private float tieTimer = 0f;
    private const float TIE_DELAY = 0.2f;

    private float recoverTimer = 0f;
    private const float RECOVER_DELAY = 2f;

    private bool justThrown = false;

    [SerializeField] private GameObject dizzyEffectPrefab;
    [SerializeField] private GameObject vanishEffectPrefab;
    [SerializeField] private float vanishDelay = 0.2f;

    private bool hasVanished = false;
    private Animator _an;

    public override FightState CurrentFightState
    {
        get
        {
            if (justThrown)
            {
                justThrown = false;
                return FightState.None;
            }

            if (isCaught || isTied || isThrown)
                return FightState.Fight;

            return FightState.None;
        }
    }

    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody2D>();
        _an = GetComponent<Animator>();
    }

    protected override void Update()
    {
        base.Update();

        if (isTied && !isThrown)
        {
            tieTimer += Time.deltaTime;
            _an.SetBool("Bound", true);

            if (tieTimer >= TIE_DELAY && Input.GetMouseButtonDown(0))
            {
                CoinBurstEffect burst = GetComponent<CoinBurstEffect>();
                if (burst != null)
                {
                    burst.DropCoins();
                }
                Debug.Log("[Snail] 左クリック入力 → 投げる");
                Throw();
            }
        }
    }

    public override void OnWireCaught()
    {
        if (isThrown)
        {
            Debug.Log("[Snail] すでに投げられているため、再キャッチ拒否");
            WireController wc = FindObjectOfType<WireController>();
            if (wc != null) wc.BreakWire();
            return;
        }
        else
        {
            isCaught = true;
            isTied = true;
            tieTimer = 0f;
            rb.bodyType = RigidbodyType2D.Static;
            GameManager.Instance.stop = true;

            Debug.Log("[Snail] ワイヤーに捕まりました（OnWireCaught）");
        }
    }

    private void Throw()
    {
        isCaught = false;
        isThrown = true;
        isTied = false;
        justThrown = true;

        recoverTimer = 0f;
        rb.bodyType = RigidbodyType2D.Dynamic;

        Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mouseWorldPos - (Vector2)transform.position).normalized;
        float throwPower = 15f;
        rb.AddForce(direction * throwPower, ForceMode2D.Impulse);

        GameManager.Instance.stop = false;

        WireController wc = FindObjectOfType<WireController>();
        if (wc != null) wc.BreakWire();

        _an.SetBool("Bound", false);
        _an.SetTrigger("Dizzy");

        if (dizzyEffectPrefab != null)
        {
            SoundManager.Instance.PlaySE(10);
            Vector3 offset = new Vector3(0, 1.5f, 0);
            Instantiate(dizzyEffectPrefab, transform.position + offset, Quaternion.identity, transform);
        }

        // 3秒後に消滅処理開始
        StartCoroutine(VanishSequence(3f));

        Debug.Log($"[Snail] 投げ処理完了 → 方向: {direction}, パワー: {throwPower}");
    }

    private System.Collections.IEnumerator VanishSequence(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (hasVanished) yield break;
        hasVanished = true;

        // スプライト非表示
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.enabled = false;

        // パーティクル再生
        if (vanishEffectPrefab != null)
            Instantiate(vanishEffectPrefab, transform.position, Quaternion.identity);

        // SE再生
        SoundManager.Instance.PlaySE(26);

        // 敵カウント減少
        EnemyManager.Instance.enemyCount--;

        // 少し待ってからDestroy
        yield return new WaitForSeconds(vanishDelay);
        Destroy(gameObject);
    }

    private void Recover()
    {
        isThrown = false;
        isCaught = false;
        recoverTimer = 0f;
        Debug.Log("[Snail] 動作復帰 → SnailControllerが再開可能に");
    }

    public bool IsBeingHandled()
    {
        return isTied;
    }

    public override bool CanBeCaught()
    {
        if (!isThrown)
        {
            return true;
        }
        else
        {
            Debug.Log("[Snail] 投げられているため、キャッチ不可");
            return false;
        }
    }

    public bool IsThrown()
    {
        return isThrown;
    }
}
