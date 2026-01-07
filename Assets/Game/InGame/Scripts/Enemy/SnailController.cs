using UnityEngine;

public class SnailController : MonoBehaviour
{
    // === 参照 ===
    private Rigidbody2D rb;
    private GameObject player;
    private Animator _an;
    private EnemyCatchToWire ec;

    // === ステータス関連 ===
    private const int maxHp = 20;
    private int hp;

    // === 移動と行動 ===
    private Vector2 vec;
    private Vector2 playerPos;

    [SerializeField] private float moveSpeed = 3.0f;

    // === ランダム移動用 ===
    private float interval = 1f;
    private float t;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.Find("Player");
        _an = GetComponent<Animator>();
        ec = GetComponent<EnemyCatchToWire>();

        hp = maxHp;
    }

    private void Update()
    {
        // ワイヤー操作中は行動停止
        if (GetComponent<SnailCatchToWire>()?.enabled == true &&
            GetComponent<SnailCatchToWire>().IsBeingHandled())
        {
            Debug.Log("[Snail] ワイヤー操作中のため、通常行動を停止");
            return;
        }

        if (!GameManager.Instance.stop)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;

            Move();
            PlayerChaser();
            ChangeCharacterFront(0.8f);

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

    private bool PlayerChaser()
    {
        playerPos = player.transform.position;
        const float range = 50f;
        const float speed = 0.5f;

        int layerMask = ~(1 << 6 | 1 << 2);
        Vector2 direction = playerPos - (Vector2)transform.position;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, range, layerMask);
        if (hit && hit.collider.CompareTag("Player"))
        {
            float diffX = playerPos.x - transform.position.x;
            float diffY = playerPos.y - transform.position.y;

            vec.x = (diffX < 0) ? -speed : speed;

            if (Mathf.Abs(diffX) < 3f && Mathf.Abs(diffY) < 1f)
            {
                vec.x = 0;
                return true;
            }
        }

        return false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("[Snail] プレイヤーに接触！ダメージ＋ノックバック");
            int damage = 10;
            HPManager.Instance.DecreaseHp(damage);
            PlayerController.Instance.NockBack(transform.position, damage * 3);
        }
    }
}
