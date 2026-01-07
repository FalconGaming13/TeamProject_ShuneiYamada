using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static EnemyCatchToWire;

/// <summary>
/// ワイヤー操作とスタミナ管理を行うクラス
/// </summary>
public class WireController : SingletonMonoBehaviour<WireController>
{
    // === UI関連 ===
    public Image cursor;
    public Slider _sl; // スタミナバー

    // === ワイヤー関連 ===
    public GameObject ray; // ワイヤー先端のPrefab
    private GameObject prefab;
    private LineRenderer _lr;
    private SpringJoint2D _sj;

    // === ワイヤーで接続される対象 ===
    private EnemyCatchToWire ec;
    private GameObject ore;


    // === 状態管理 ===
    public static bool wire;
    private bool canDropOre;
    private Vector3 wireLine;

    // === スタミナ関連 ===
    private bool notDecreaseStamina;
    private int maxStamina = 100;
    private int stamina;
    private float t;
    private const float interval = 0.1f;

    // === アニメーション管理 ===
    private int wireAnimationTime;
    private float wireT;
    private const float wireInterval = 0.01f;

    void Start()
    {
        wire = false;
        stamina = maxStamina;
        t = 0;
    }

    void Update()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

        WireControl(mousePos, 50f);

        if (!wire)
        {
            t += Time.deltaTime;
            if (t > interval)
            {
                StaminaController(1); // 回復
                t = 0;
            }
        }

        _sl.enabled = !GameManager.Instance.stop && wire;
    }

    public void UseProtein()
    {
        notDecreaseStamina = true;
        StartCoroutine(NotDereatTime());
    }

    IEnumerator NotDereatTime()
    {
        yield return new WaitForSeconds(10);

        notDecreaseStamina = false;

        yield return null;
    }

    /// <summary>
    /// スタミナ加減処理
    /// </summary>
    void StaminaController(int value)
    {
        if (notDecreaseStamina == true && value < 0)
        {
            value = 0;
        }
        stamina = Mathf.Clamp(stamina + value, 0, maxStamina);
        _sl.value = (float)stamina / maxStamina;
    }

    /// <summary>
    /// ワイヤーの挙動全般
    /// </summary>
    void WireControl(Vector2 mousePos, float maxDistance)
    {
        Vector2 origin = new Vector2(transform.position.x, transform.position.y);
        int layerMask = ~(1 << 2 | 1 << 3); // Playerレイヤー除外

        Vector2 dir = mousePos - origin;
        RaycastHit2D hit = Physics2D.Raycast(origin, dir, maxDistance, layerMask);

        // ワイヤーを撃つ処理
        if (hit && !wire)
        {
            if (Input.GetMouseButtonDown(0) && ec == null)
            {
                SoundManager.Instance.PlaySE(4);
                prefab = Instantiate(ray, hit.point, Quaternion.identity);
                _lr = prefab.GetComponent<LineRenderer>();
                _sj = prefab.GetComponent<SpringJoint2D>();
                wireLine = Vector3.zero;
                wire = true;

                if (hit.collider.gameObject.layer == 6)
                {
                    ec = hit.collider.GetComponent<EnemyCatchToWire>();

                    if (ec != null && ec.CanBeCaught())
                    {
                        SoundManager.Instance.PlaySE(1);
                        ec.OnWireCaught();
                        // 通常の接続処理
                    }
                    else
                    {
                        Debug.Log("[Wire] 対象はキャッチ不可");
                        return;
                    }

                }
                else if (hit.collider.gameObject.layer == 7)
                {
                    SoundManager.Instance.PlaySE(5);
                    ore = hit.collider.gameObject;
                    canDropOre = true;
                }
            }

            cursor.color = Color.white;
        }
        else if (!wire)
        {
            cursor.color = Color.white;
        }

        // ワイヤー解除条件
        bool shouldDestroyWire =
            (Input.GetMouseButtonUp(0) && ec == null) ||
            (ec != null && ec.CurrentFightState == EnemyCatchToWire.FightState.None) ||
            (stamina <= 0) ||
            PlayerController.Instance.nockBack;

        if (shouldDestroyWire)
        {
            Destroy(prefab);
            wire = false;
            wireAnimationTime = 0;
            ec = null;
            PlayerController.Instance.nockBack = false;
        }

        // ワイヤー中の処理
        if (wire)
        {

            bool finishedAnimation = WireAniamation(15);

            _lr.SetPosition(1, transform.position); // プレイヤー側の点

            ContractWire(finishedAnimation);

            if (finishedAnimation && canDropOre)
            {
                DropOre(ore);
                canDropOre = false;
            }
        }
    }

    /// <summary>
    /// ワイヤーが飛ぶ演出
    /// </summary>
    bool WireAniamation(float maxTime)
    {
        wireLine = prefab.transform.position - transform.position;

        wireT += Time.deltaTime;
        if (wireT > wireInterval)
        {
            if (wireAnimationTime < maxTime) wireAnimationTime++;
            wireT = 0;
        }

        float rate = wireAnimationTime / maxTime;
        _lr.SetPosition(0, transform.position + (wireLine * rate));

        return rate == 1f;
    }

    /// <summary>
    /// ワイヤーを縮める処理（右クリック中）
    /// </summary>
    void ContractWire(bool active)
    {
        if (!active) return;

        _sj.connectedBody = GetComponent<Rigidbody2D>();

        if (Input.GetMouseButtonDown(1)) // 右クリック押した瞬間だけ
        {
            SoundManager.Instance.PlaySE(12); // ← 一回だけ再生される
        }

        if (Input.GetMouseButton(1))
        {
            t += Time.deltaTime;
            if (t > interval)
            {
                StaminaController(-2); // 消費
                t = 0;
            }

            _sj.autoConfigureDistance = false;
            _sj.distance -= 20f * Time.deltaTime;
        }
    }

    /// <summary>
    /// 鉱石を落とす処理
    /// </summary>
    void DropOre(GameObject targetOre)
    {
        targetOre.GetComponent<Rigidbody2D>().isKinematic = false;
        Destroy(prefab);
        wire = false;
        wireAnimationTime = 0;
    }

    /// <summary>
    /// 外部からワイヤーを強制的に解除するための関数（モグラのスタン時など）
    /// </summary>
    public void BreakWire()
    {
        if (prefab != null) Destroy(prefab);
        wire = false;
        wireAnimationTime = 0;
        ec = null;
        PlayerController.Instance.nockBack = false;
    }
}
