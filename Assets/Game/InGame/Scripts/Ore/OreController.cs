using TMPro;
using UnityEngine;

public class OreController : MonoBehaviour
{
    // 追加（2025/06/18)
    [SerializeField] private CrystalPouch crystalPouch;      // インベントリアセットを指定
    [SerializeField] private CrystalData thisCrystalData;    // この鉱石が何かを指定

    GameObject player;
    Animator an;
    Rigidbody2D rb;

    int maxChild;
    int nowChild;
    void Start()
    {
        player = GameObject.Find("Player");
        an = player.GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        maxChild = this.transform.childCount;
        ChildActiveController(1);

        InitRotation(this.transform.eulerAngles.z);
    }

    void Update()
    {
        if (CheckPLayer(3) && PlayerController.Instance.CheckOnFloor() && nowChild < maxChild)
        {
            if (PlayerController.Instance.mining == true)
            {
                ChildActiveController(nowChild + 1);
                PlayerController.Instance.mining = false;
                if (nowChild == maxChild)
                SoundManager.Instance.PlaySE(7);
                rb.isKinematic = false;
            }
            else if (Input.GetKeyDown(KeyCode.F))
            {
                SoundManager.Instance.PlaySE(6);
                an.SetTrigger("Mining");
            }
        }
        else if(CheckPLayer(8) && nowChild == maxChild)
        {
            int rate = 300;
            rb.AddForce((player.transform.position - this.transform.position) * rate* Time.deltaTime);
        }
    }

    /// <summary>
    /// このオブジェクトのローテイションを岩に対して垂直にする
    /// </summary>
    void InitRotation(float initRotation)
    {
        int mathRot = 0;
        float initHitRot = -1;
        for (int r = 0, maxR = 360; r < maxR; r++)
        {
            this.transform.rotation = Quaternion.Euler(0, 0, initRotation + r);

            int layerMask = ~(1 << 7);

            Ray2D ray = new Ray2D(this.transform.position, -transform.up);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, 0.02f, layerMask);
            if (hit == true)
            {
                if (initHitRot == -1)
                    initHitRot = initRotation + r;
                mathRot++;
            }
        }

        this.transform.rotation = Quaternion.Euler(0, 0, initHitRot + (mathRot / 2));
    }

    /// <summary>
    /// プレイヤーがdisの距離の範囲内に入ったらtrueを返す
    /// </summary>
    bool CheckPLayer(int dis)
    {
        Vector2 playerPos = player.transform.position;
        Vector2 thisPos = this.transform.position;
        int layerMask = 1 << 3;

        if (thisPos.x - (dis + 2) < playerPos.x && playerPos.x < thisPos.x + (dis + 2))
        {
            Ray2D ray = new Ray2D(thisPos, playerPos - thisPos);
            Debug.DrawRay(ray.origin, ray.direction * dis, Color.red);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, dis, layerMask);
            if (hit == true)
                return true;
        }
        return false;
    }

    /// <summary>
    /// 子オブジェクトの表示を変更する
    /// </summary>
    void ChildActiveController(int childNum)
    {
        if (0 < childNum)
            for (int n = 0; n < maxChild; n++)
            {
                if (n == childNum - 1)
                {
                    this.transform.GetChild(n).gameObject.SetActive(true);
                    nowChild = childNum;
                }
                else
                this.transform.GetChild(n).gameObject.SetActive(false);
            }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.name == "Player" && nowChild == maxChild)
        {
            //当たった時の処理
            Debug.Log("GetOre");
            crystalPouch.AddItem(thisCrystalData); // インベントリに鉱石を追加
            SoundManager.Instance.PlaySE(8); // 鉱石を取得した音を再生
            Destroy(this.gameObject);
        }
    }
}
