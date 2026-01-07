using System.Collections;
using UnityEngine;

public class PlayerController : SingletonMonoBehaviour<PlayerController>
{
    private ItemData currentSelectedItem;
    [SerializeField] private ItemPouch itemPouch;
    [SerializeField] private GameObject potion;
    [SerializeField] private GameObject bomb;
    [SerializeField] private GameObject protein;
    [SerializeField] private ItemPouchUIController pouchUIController;


    public HPManager hpm;

    public bool nockBack;

    public bool mining;

    [SerializeField] private GameObject inventryPanel;

    Rigidbody2D _rb;

    Animator _ant;

    Vector2 speed;
    float walk = 250;
    float jump = 4000;

    bool wire;

    Vector3 scale;

    const float interval = 0.4f;
    float t;

    bool fall;

    void Start()
    {
        Application.targetFrameRate = 60;

        _rb = GetComponent<Rigidbody2D>();

        _ant = GetComponent<Animator>();

        nockBack = false;

        scale = transform.localScale;
    }

    void Update()
    {
        //WireControllerスクリプトからwireを取得
        wire = WireController.wire;

        //ワイヤーがあるときはコントロールできない
        if (wire == false &&
            !_ant.GetCurrentAnimatorStateInfo(0).IsName("MiningAnimation") &&
            0 < hpm.Hp &&
            GameManager.Instance.stop == false)
        {
            _rb.bodyType = RigidbodyType2D.Dynamic;
            Controller();

            //Eキーを押すとアイテムを使う
            if (Input.GetKeyDown(KeyCode.E))
                UseItems();
        }
        else if (GameManager.Instance.stop == true)
        {
            _rb.bodyType = RigidbodyType2D.Static;
        }

        //Playerのアニメーション
        PlayerAnimationController();

        //idling時のアニメーション
        EyeAnimation();
    }

    /// <summary>
    /// プレイヤーへダメージを与える位置とそのダメージ量に応じて
    /// ノックバックする方向や大きさが変わる
    /// </summary>
    public void NockBack(Vector2 fromTransform, int damage)
    {
        SoundManager.Instance.PlaySE(11);

        Vector2 force = new Vector2(30, 20);

        if (fromTransform.x < this.transform.position.x)
        {
            force.x *= 1;
        }
        else if (this.transform.position.x < fromTransform.x)
        {
            force.x *= -1;
        }

        //ダメージに応じてノックバックの力を大きくする
        force *= damage / 20;

        _rb.velocity = (force);

        // 被弾アニメーショントリガー
        _ant.SetTrigger("Hit");

        nockBack = true;
        mining = false;
    }

    /// <summary>
    /// walkアニメーションの操作
    /// </summary>
    void PlayerAnimationController()
    {
        // ワイヤーのアニメーション
        if (wire == true)
        {
            _ant.SetBool("Wire", true);
            _ant.SetBool("Walk", false);
            _ant.SetBool("Jump", false);
        }
        else
            _ant.SetBool("Wire", false);

        //プレイヤーのxベクトルがほぼイコール0じゃなかったらWalkアニメーション
        if ((_rb.velocity.x < -0.015f || 0.015f < _rb.velocity.x) &&
            CheckOnFloor() == true && !_ant.GetCurrentAnimatorStateInfo(0).IsName("MiningAnimation"))
        {
            float vel = _rb.velocity.x < 0 ? -(_rb.velocity.x) : _rb.velocity.x;
            _ant.speed = vel / 10f;
            _ant.SetBool("Walk", true);
        }
        else
        {
            _ant.speed = 1;
            _ant.SetBool("Walk", false);
        }

        if (CheckOnFloor() == false)
        {
            _ant.SetBool("Fly", true);
        }
        else if (_rb.velocity.y < -1)
        {
            _ant.SetBool("Jump", false);
            _ant.SetBool("Fly", false);
        }

        if (CheckOnFloor() == true && hpm.Hp <= 0)
        {
            _ant.SetBool("Dead", true);
            this.gameObject.layer = 2;
        }
    }

    /// <summary>
    /// プレイヤーの目の動作(ランダムで)
    /// </summary>
    void EyeAnimation()
    {
        t += GameManager.Instance.mydeltaTime;

        if (interval < t)
        {
            if (Random.Range(0, 100) < 10)
            {
                _ant.SetTrigger("CloseEye");
            }

            t = 0;
        }
    }

    void FallDamage()
    {
        //床についているときに
        if (_rb.velocity.y < -30f && CheckOnFloor() == true && fall == false)
        {
            HPManager.Instance.DecreaseHp(10);
        }
        fall = CheckOnFloor();
    }

    /// <summary>
    /// プレイヤーのコントローラー
    /// </summary>
    void Controller()
    {
        //A,Dキーで横移動
        speed = Vector2.zero;
        if (Input.GetKey(KeyCode.A))
        {
            speed.x = -walk;
            this.transform.localScale = new Vector3(-scale.x, scale.y, scale.z);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            speed.x = walk;
            this.transform.localScale = scale;
        }


        //Spaceキーでジャンプ
        if (Input.GetKeyDown(KeyCode.Space) && CheckOnFloor() == true)
        {
            SoundManager.Instance.PlaySE(13);
            _rb.AddForce(new Vector2(0, jump));
            _ant.SetBool("Jump", true);
        }

        //Tabキーを押したときにインベントリの表示を切り替える
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (inventryPanel.activeSelf == true)
            {
                inventryPanel.SetActive(false);
            }
            else
            {
                inventryPanel.SetActive(true);
            }
        }

        if (_rb.velocity.magnitude < 7f)
            _rb.AddForce(speed * 100f * Time.deltaTime); // ← 100倍
    }

    /// <summary>
    /// プレイヤーの下に例を飛ばしてコライダーがあるかどうか確認する
    /// </summary>
    public bool CheckOnFloor()
    {
        //プレイヤー以外にレイをあてる
        int layerMask = ~(1 << 3);

        const float dir = 1.5f;
        for (float r = -0.75f; r <= 0.75f; r += 0.25f)
        {
            Ray2D ray = new Ray2D(new Vector2(transform.position.x, transform.position.y - 0.5f), new Vector2(r, -1));
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, dir, layerMask);
            if (hit == true)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 現在選ばれているアイテムをプレイヤーの位置に出す
    /// </summary>
    void UseItems()
    {
        currentSelectedItem = pouchUIController.GetSelectedItem();

        if (itemPouch.UseItem(currentSelectedItem))
        {
            // アイテムに応じた処理
            if (currentSelectedItem.itemName == "ダイナマイト")
            {
                SoundManager.Instance.PlaySE(19);
                pouchUIController.RefreshUI();
                Instantiate(bomb, this.transform.position, Quaternion.identity);
            }
            else if (currentSelectedItem.itemName == "ポーション")
            {
                SoundManager.Instance.PlaySE(17);
                pouchUIController.RefreshUI();
                HPManager.Instance.IncreaseHp(10);//hp回復関数
                Debug.Log("ポーション使用！");
            }
            else if (currentSelectedItem.itemName == "プロテインバー")
            {
                SoundManager.Instance.PlaySE(18);
                pouchUIController.RefreshUI();
                WireController.Instance.UseProtein();
                Debug.Log("プロテイン使用！");
            }
        }
        else
        {
            Debug.Log("そのアイテムは持っていません！");
        }
    }

    /// <summary>
    /// 現在選ばれているアイテムをセットする
    /// </summary>
    /// <param name="item"></param>
    public void SetSelectedItem(ItemData item)
    {
        currentSelectedItem = item;
    }

    public void Mining()
    {
        mining = true;
    }

    public void SoundDead()
    {
        SoundManager.Instance.PlaySE(21);
    }
}