using UnityEngine;

public class EnemyDestroyer : MonoBehaviour
{
    void Update()
    {
        if (CheckIntoWall() == true ||
            this.transform.position.y < -1000 || 25 < this.transform.position.y)
        {
            Destroy(gameObject);
            EnemyManager.Instance.enemyCount--;
        }
    }

    bool CheckIntoWall()
    {
        //エネミーのレイヤーだけレイが当たらないようにする
        int layerMask = ~(1 << 6 | 1 << 3);

        Ray2D ray = new Ray2D(this.transform.position, Vector2.zero);
        RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction, 0, layerMask);
        if (hit == true)
        {
            return true;
        }
        else
            return false;
    }
}
