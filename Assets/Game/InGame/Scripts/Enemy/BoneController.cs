using UnityEngine;

public class BoneController : MonoBehaviour
{
    private Rigidbody2D rb;
    public float speed = 10f;
    public float lifeTime = 15f;
    private Vector2 direction;
    private bool hasReflected = false;

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = direction * speed;
        Destroy(gameObject, lifeTime);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = direction * speed;
        {
            Destroy(gameObject, lifeTime);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HPManager.Instance.DecreaseHp(10);
            PlayerController.Instance.NockBack(transform.position, 15 * 2);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Wire") && !hasReflected)
        {
            SoundManager.Instance.PlaySE(15);
            direction = -direction;
            rb.velocity = direction * speed;
            hasReflected = true;
            Debug.Log("[Bone] ワイヤーに当たって跳ね返った！");
        }
        else if (other.CompareTag("Nyolo"))
        {
            Destroy(gameObject);
            Debug.Log("[Bone] 壁に当たって消えました");
        }
    }



}
