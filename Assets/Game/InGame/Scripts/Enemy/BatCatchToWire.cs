using UnityEngine;
using TMPro;

/// <summary>
/// Bat用：引っ張り合いで勝負する敵
/// </summary>
public class BatCatchToWire : EnemyCatchToWire
{
    [SerializeField] private GameObject vanishEffectPrefab;
    private int fightCountPlayer;
    private int fightCountEnemy;
    private float fightTime;

    private GameObject dizzyEffectInstance;
    [SerializeField] private GameObject dizzyEffectPrefab;

    [SerializeField] private TextMeshProUGUI fightText;

    [SerializeField] private Transform canvasRoot;



    private float dizzyTimer = 0f;
    private bool isDizzy = false;
    private const float dizzyDuration = 3f;


    private const float FIGHT_INTERVAL = 0.5f;

    private FightState fightState = FightState.None;

    public override FightState CurrentFightState => fightState;

    protected override void Update()
    {
        base.Update();

        // 表示更新（戦闘中のみ）
        if (fightText != null)
        {
            if (fightState == FightState.Fight)
            {
                fightText.text = fightCountPlayer.ToString(); // 連打数表示
            }
            else
            {
                fightText.text = ""; // 戦闘外では非表示
            }
        }
        // Textの反転補正
        if (fightText != null)
        {
            Vector3 textScale = fightText.transform.localScale;
            float batScaleX = transform.localScale.x;
            textScale.x = (batScaleX >= 0) ? 1 : -1;
            fightText.transform.localScale = textScale;
        }



        if (stun && !isDizzy)
        {
            // スタンが始まった瞬間に一度だけ処理
            isDizzy = true;
            dizzyTimer = 0f;

            if (dizzyEffectPrefab != null)
            {
                Vector3 offset = new Vector3(0, 1.2f, 0);
                dizzyEffectInstance = Instantiate(dizzyEffectPrefab, transform.position + offset, Quaternion.identity);
                dizzyEffectInstance.transform.SetParent(transform); // 追従
            }
        }

        if (isDizzy)
        {
            dizzyTimer += Time.deltaTime;
            if (dizzyTimer >= dizzyDuration)
            {
                // スタンエフェクト削除
                if (dizzyEffectInstance != null)
                    Destroy(dizzyEffectInstance);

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
        }


        if (fightState == FightState.Fight)
        {
            HandleFight();

            switch (EvaluateFightResult())
            {
                case 0:
                    Debug.Log("Lose");
                    fightState = FightState.Lose;
                    break;
                case 1:
                    Debug.Log("Win");
                    SoundManager.Instance.PlaySE(10);
                    // スタン処理の途中で呼ぶ
                    CoinBurstEffect burst = GetComponent<CoinBurstEffect>();
                    if (burst != null)
                    {
                        burst.DropCoins();
                    }
                    stun = true;
                    fightState = FightState.Win;
                    break;
            }
        }
        else if (fightState != FightState.None)
        {
            EndFight();
        }
    }

    public override void OnWireCaught()
    {
        if (stun)
        {
            Debug.Log("[Bat] スタン中のためワイヤーキャッチ拒否");
            return; // スタン中は何も処理しない
        }

        if (fightState != FightState.None)
        {
            Debug.Log("[Bat] 既にワイヤー接続中のため再キャッチ拒否");
            return;
        }
        fightState = FightState.Fight;
        GameManager.Instance.stop = true;
        animator.SetBool("Catch", true);
    }

    private void HandleFight()
    {
        fightTime += Time.deltaTime;
        if (fightTime >= FIGHT_INTERVAL)
        {
            fightCountEnemy++;
            fightTime = 0;
        }

        if (Input.GetMouseButtonDown(0))
        {
            SoundManager.Instance.PlaySE(9);
            fightCountPlayer++;
        }
    }

    private int EvaluateFightResult()
    {
        if (fightCountPlayer >= 10)
        {
            animator.SetTrigger("Dizzy"); // プレイヤー勝利時にスタンアニメ再生
            stun = true;
            fightState = FightState.Win;
            return 1;
        }
        if (fightCountEnemy >= 10) return 0;
        return -1;
    }

    private void EndFight()
    {
        animator.SetBool("Catch", false);
        GameManager.Instance.stop = false;

        fightCountPlayer = 0;
        fightCountEnemy = 0;
        fightState = FightState.None;
    }
}
