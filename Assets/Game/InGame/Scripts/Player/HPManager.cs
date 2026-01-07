using UnityEngine.UI;

public class HPManager : SingletonMonoBehaviour<HPManager>
{
    private Slider _sl;

    private const float MaxHp = 100;
    public float Hp;
    void Start()
    {
        _sl = GetComponent<Slider>();
        Hp = MaxHp;
    }

    /// <summary>
    /// 入れた数値分Hpを増やす
    /// </summary>
    public void IncreaseHp(int addValue)
    {
        //Hpを数値分増やす
        Hp += addValue;

        //hpがmaxHpを超えたらmaxHpに合わせる
        if (MaxHp < Hp)
            Hp = MaxHp;

        //現在のhpをsliderへ表示する
        _sl.value = Hp / MaxHp;
    }

    /// <summary>
    /// 入れた数値分Hpを減らす
    /// </summary>
    public void DecreaseHp(int subtractValue)
    {
        //Hpを数値分減らす
        Hp -= subtractValue;

        //hpがmaxHpを超えたらmaxHpに合わせる
        if (Hp < 0)
            Hp = 0;

        //現在のhpをsliderへ表示する
        _sl.value = Hp / MaxHp;
    }
}
