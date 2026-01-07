using UnityEngine;

public class BatController : MonoBehaviour
{
    // ===== コンポーネント参照 =====
    private Rigidbody2D rb;
    private GameObject player;
    private Animator animator;
    private BatCatchToWire wireStatus;

    // ===== 移動処理用 =====
    private Vector2 vec;
    private Vector2 playerPos;

    // ===== 定数（ゲームバランス）=====
    private const int MaxHp = 50;
    private const float MoveIntervalMin = 0.5f;   // 移動更新の最小間隔
    private const float MoveIntervalMax = 2.0f;   // 移動更新の最大間隔
    private const float DetectionRange = 50f;     // プレイヤー検知距離
    private const float LockRangeX = 3f;          // 攻撃するためのX範囲
    private const float LockRangeY = 2f;          // 攻撃するためのY範囲
    private const float AttackCooldown = 1.0f;    // 攻撃クールタイム

    [SerializeField] private float moveSpeed = 3.0f; // 移動スピード（1秒あたり）

    // ===== 状態変数 =====
    private int hp;
    private float moveTimer;
    private float attackTimer;
    private bool canAttack = true;

    // ===== ワイヤーバトル状態管理 =====

    // 初期化
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.Find("Player");
        animator = GetComponent<Animator>();
        wireStatus = GetComponent<BatCatchToWire>();

        hp = MaxHp;
    }

    // 毎フレーム処理
    private void Update()
    {
        // スタン中は物理有効化、それ以外は通常行動
        if (wireStatus.stun)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
        }
        else if (!GameManager.Instance.stop)
        {
            rb.bodyType = RigidbodyType2D.Static;
            HandleMovement(); // 通常行動処理
        }

        // HPが尽きたら削除
        if (hp <= 0)
        {
            Destroy(gameObject);
            EnemyManager.Instance.enemyCount--;
        }
    }

    /// <summary>
    /// 敵の移動・追跡・向き変更をまとめて処理
    /// </summary>
    private void HandleMovement()
    {
        UpdateRandomMovement();    // ランダム移動（プレイヤー未発見時）
        DetectAndChasePlayer();    // プレイヤー発見時の追跡処理
        UpdateFacingDirection();   // 向き調整

        // ワイヤーバトル未発生かつ攻撃可能なら移動
        if (canAttack && wireStatus.CurrentFightState == EnemyCatchToWire.FightState.None)
        {
            transform.Translate(vec * moveSpeed * Time.deltaTime);
        }
    }

    /// <summary>
    /// 一定時間ごとにランダムな動きをする処理
    /// </summary>
    private void UpdateRandomMovement()
    {
        moveTimer += Time.deltaTime;
        if (moveTimer >= Random.Range(MoveIntervalMin, MoveIntervalMax))
        {
            // 一度止まってからまた動く、を繰り返す
            vec = (vec != Vector2.zero) ? Vector2.zero : new Vector2(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f));
            moveTimer = 0f;
        }
    }

    /// <summary>
    /// プレイヤーを見つけたら方向ベクトルを設定し、攻撃判定も行う
    /// </summary>
    private void DetectAndChasePlayer()
    {
        playerPos = player.transform.position;
        Vector2 direction = playerPos - (Vector2)transform.position;

        // プレイヤーとの間に障害物がなければ追跡対象とする
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, DetectionRange, ~(1 << 6 | 1 << 2));
        if (hit && hit.collider.CompareTag("Player"))
        {
            int readyToAttack = 0;

            // 横方向の追跡と攻撃判定
            if (Mathf.Abs(direction.x) < DetectionRange)
            {
                vec.x = (playerPos.x < transform.position.x) ? -1f : 1f;

                if (Mathf.Abs(direction.x) < LockRangeX)
                {
                    vec.x = 0f;
                    readyToAttack++;
                }
            }

            // 縦方向の追跡と攻撃判定
            if (Mathf.Abs(direction.y) < DetectionRange)
            {
                vec.y = (playerPos.y < transform.position.y) ? -1f : 1f;

                if (direction.y > -LockRangeY && direction.y < 0)
                {
                    vec.y = 0f;
                    readyToAttack++;
                }
            }

            // 両軸で近ければ攻撃開始
            if (readyToAttack > 1)
            {
                TryAttack(30);
            }
        }
    }

    /// <summary>
    /// 敵の向きを移動方向に応じて左右反転する
    /// </summary>
    private void UpdateFacingDirection()
    {
        if (vec.x > 0)
            transform.localScale = new Vector3(-1, 1, 1);
        else if (vec.x < 0)
            transform.localScale = new Vector3(1, 1, 1);
    }

    /// <summary>
    /// プレイヤーへの攻撃処理（クールタイム管理）
    /// </summary>
    private void TryAttack(int damage)
    {
        if (!canAttack) return;

        attackTimer += Time.deltaTime;
        if (attackTimer >= AttackCooldown)
        {
            animator.SetTrigger("Atk");
            HPManager.Instance.DecreaseHp(damage);
            PlayerController.Instance.NockBack(transform.position, damage);

            attackTimer = 0f;
            canAttack = false;
        }
    }

    /// <summary>
    /// アニメーションイベントから呼ばれる、攻撃終了時の処理
    /// </summary>
    public void AtackEnd()
    {
        canAttack = true;
    }
}
