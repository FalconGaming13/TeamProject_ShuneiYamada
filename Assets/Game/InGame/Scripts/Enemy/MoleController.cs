using UnityEngine;
using System.Collections;

public class MoleController : MonoBehaviour
{
    private Rigidbody2D rb;
    private GameObject player;
    private Animator _an;
    private MoleCatchToWire wireHandler;


    [SerializeField] private float moveSpeed = 3.0f;

    private const int maxHp = 20;
    private int hp;

    //private const float intervalAtk = 1.0f;
    //private float atkT;
    private bool canAtk;

    private bool isAttacking = false; // ← 追加

    private Vector2 playerPos;
    private Vector2 vec;

    private float interval = 1.0f;
    private float t;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.Find("Player");
        _an = GetComponent<Animator>();
        wireHandler = GetComponent<MoleCatchToWire>();

        canAtk = true;
        hp = maxHp;
    }

    void Update()
    {
        if (!wireHandler.IsStunned())  // ← Mole単体のスタン判定で動きを制御
        {
            rb.bodyType = RigidbodyType2D.Dynamic;

            Move();
            PlayerChaser();
            ChangeCharacterFront(1.0f);

            _an.SetBool("Walk", CheckMove());
            transform.Translate(vec * moveSpeed * Time.deltaTime);
        }
        else
        {
            rb.bodyType = RigidbodyType2D.Static;
        }

        CheckRotate();

        if (hp <= 0 || transform.position.y < -1000f)
        {
            Destroy(gameObject);
            EnemyManager.Instance.enemyCount--;
        }
    }

    void CheckRotate()
    {
        float z = transform.localEulerAngles.z;
        if (180 < z && z < 315)
            transform.localRotation = Quaternion.Euler(0, 0, -45);
        else if (45 < z && z < 180)
            transform.localRotation = Quaternion.Euler(0, 0, 45);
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

    bool CheckMove()
    {
        return vec.x != 0;
    }

    void ChangeCharacterFront(float scale)
    {
        if (vec.x > 0)
            transform.localScale = new Vector3(-scale, scale, scale);
        else if (vec.x < 0)
            transform.localScale = new Vector3(scale, scale, scale);
    }

    void PlayerChaser()
    {
        playerPos = player.transform.position;

        const float detectRange = 50f;
        const float chaseSpeed = 0.5f;
        int layerMask = ~(1 << 6 | 1 << 2);

        Vector2 direction = playerPos - (Vector2)transform.position;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, detectRange, layerMask);

        if (hit && hit.collider.CompareTag("Player"))
        {
            vec.x = (playerPos.x < transform.position.x) ? -chaseSpeed : chaseSpeed;

            if (Mathf.Abs(playerPos.x - transform.position.x) < 3f && canAtk)
            {
                StartCoroutine(AttackWithDelay());

                if (Mathf.Abs(playerPos.x - transform.position.x) < 1f)
                    vec.x = 0;
            }
        }
    }

    private IEnumerator AttackWithDelay()
    {
        if (isAttacking) yield break;

        isAttacking = true;
        canAtk = false;

        wireHandler?.StartAttackWindow();
        yield return new WaitForSeconds(1f);

        if (wireHandler == null || !wireHandler.IsStunned())
        {
            _an.SetTrigger("Atk");
        }

        wireHandler?.EndAttackWindow();
        //atkT = 0f;
        canAtk = true;
        isAttacking = false;
    }

    public void AtackEnd()
    {
        const float range = 3f;
        int damage = 30;
        int layerMask = ~(1 << 6);
        Vector2 direction = playerPos - (Vector2)transform.position;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction, range, layerMask);
        if (hit && hit.collider.CompareTag("Player"))
        {
            HPManager.Instance.DecreaseHp(damage);
            PlayerController.Instance.NockBack(transform.position, damage);
        }
    }
}