using UnityEngine;

public class BombController : MonoBehaviour
{
    private Animator antor;

    const float bombRange = 5;

    float t;
    const float interval = 3;
    void Start()
    {
        antor = GetComponent<Animator>();
        t = 0;
    }

    void Update()
    {
        t += GameManager.Instance.mydeltaTime;

        if (interval < t)
        {
            SoundManager.Instance.PlaySE(20);
            antor.SetTrigger("Explosion");

            t = 0;
        }
    }

    /// <summary>
    /// 当たったコライダーのオブジェクトを消す
    /// </summary>
    void CheckHit()
    {
        const int layerMask = ~(1 << 2 | 1 << 3);
        for (float x = -1; x < 1; x += 0.1f)
        {
            Ray2D rayUp = new Ray2D(transform.position, new Vector2(x, 1));//xが-1から1まで0.1区切りで上方向にレイを飛ばす
            Ray2D rayDown = new Ray2D(transform.position, new Vector2(x, -1));//上の下方向バージョン
            RaycastHit2D hitUp = Physics2D.Raycast(rayUp.origin, rayUp.direction, bombRange, layerMask);
            RaycastHit2D hitDown = Physics2D.Raycast(rayDown.origin, rayDown.direction, bombRange, layerMask);

            //当たったコライダーを消す
            if (hitUp == true)
            {
                Destroy(hitUp.collider.gameObject);
            }
            else if (hitDown == true)
            {
                Destroy(hitDown.collider.gameObject);
            }
        }
    }

    void Destroyer()
    {
        CheckHit();
        Destroy(gameObject);
    }
}