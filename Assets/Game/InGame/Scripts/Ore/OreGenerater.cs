using UnityEngine;

public class OreGenerater : MonoBehaviour
{
    const int randomRange = 100;//高いほど鉱石が出にくい

    public GameObject[] _oreObject;

    void Start()
    {
        Generater(20);

        Destroy(gameObject);
    }

    /// <summary>
    /// 鉱石をランダムの位置に生成する
    /// </summary>
    void Generater(float dis)
    {
        //オブジェクトを回転させて周り360度にレイを飛ばす
        for (int r = 0; r < 360; r++)
        {
            this.transform.rotation = Quaternion.Euler(0, 0, r);
            Ray2D ray = new Ray2D(this.transform.position, this.transform.up);
            RaycastHit2D hit = Physics2D.Raycast(ray.origin, ray.direction * dis);
            if (hit == true && Random.Range(0, randomRange) == 0)
            {
                Vector2 hitPos = hit.point;
                Vector2 pos = this.transform.up * 0.01f;
                hitPos -= pos;
                Instantiate(SelectOre(), hitPos, Quaternion.Euler(0, 0, r));
                r += 15;
            }
        }
    }

    /// <summary>
    /// オブジェクトをランダムで選ぶ
    /// </summary>
    GameObject SelectOre()
    {
        GameObject ore;
        int r = Random.Range(0, _oreObject.Length);
        ore = _oreObject[r];

        return ore;
    }
}
