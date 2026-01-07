using UnityEngine;

/// <summary>
/// 敵がワイヤーで捕まった際の共通動作（基底クラス）
/// </summary>
public abstract class EnemyCatchToWire : MonoBehaviour
{
    protected Animator animator;

    public bool stun;

    protected float stunTime;
    protected const float STUN_DURATION = 3f;

    public enum FightState
    {
        None,
        Fight,
        Win,
        Lose
    }

    /// <summary>
    /// 現在の引っ張り合い状態を取得（派生クラスで実装）
    /// </summary>
    public abstract FightState CurrentFightState { get; }

    protected virtual void Start()
    {
        animator = GetComponent<Animator>();
    }

    protected virtual void Update()
    {
        if (stun)
        {
            HandleStun();
        }
    }

    public abstract void OnWireCaught();

    protected virtual void HandleStun()
    {
        stunTime += Time.deltaTime;
        if (stunTime >= STUN_DURATION)
        {
            stun = false;
            stunTime = 0;
            Debug.Log("Stun Ended");
        }
    }

    // EnemyCatchToWire.cs に追記
    public virtual bool CanBeCaught()
    {
        return true; // デフォルトではキャッチ可能（他の敵が使う時用）
    }
}
