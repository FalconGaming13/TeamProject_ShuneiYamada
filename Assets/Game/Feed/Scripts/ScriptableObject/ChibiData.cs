using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// チビ（育成キャラクター）のレベル・経験値を管理するデータクラス。
/// ScriptableObjectとして作成され、他のシステム（UI, エサやりなど）とデータ共有が可能。
/// </summary>
[CreateAssetMenu(fileName = "Chibi", menuName = "Data/ChibiData")]
public class ChibiData : ScriptableObject
{
    [Header("ステータス情報")]
    public int level;       // 現在のレベル
    public int totalExp;    // 総経験値（累計）

    // =========================================================
    // 各レベルに必要な累計経験値を計算する
    // =========================================================
    /// <summary>
    /// 指定されたレベルに到達するまでに必要な「累計経験値」を計算する。
    /// 例：Lv1→2 では 10exp、Lv2→3 では 20exp（累積で30exp）
    /// </summary>
    /// <param name="level">目標レベル</param>
    /// <returns>そのレベルに必要な累計経験値</returns>
    public int GetTotalExpForLevel(int level)
    {
        int neededExp = 0;
        for (int i = 1; i <= level; i++)
        {
            neededExp += i * 10; // レベルが上がるほど必要経験値が増える
        }
        return neededExp;
    }

    // =========================================================
    // 現在の総経験値からレベルを算出
    // =========================================================
    /// <summary>
    /// 現在の総経験値(totalExp)をもとに、適切なレベルを計算して更新する。
    /// </summary>
    public void CalculateLevel()
    {
        int tempLevel = 1;

        // 次のレベルに必要な経験値を超えている限り、レベルを上げる
        while (totalExp >= GetTotalExpForLevel(tempLevel + 1))
        {
            tempLevel++;
        }

        level = tempLevel;
    }

    // =========================================================
    // 現在のレベル帯での経験値（スライダー用）
    // =========================================================
    /// <summary>
    /// 現在のレベルにおける「経験値ゲージの進行度」を返す。
    /// 例：Lv2（累計30exp）でtotalExpが40なら → 10expを返す。
    /// </summary>
    /// <returns>現在レベル内での経験値量</returns>
    public int GetCurrentLevelExp()
    {
        return totalExp - GetTotalExpForLevel(level);
    }

    // =========================================================
    // 次のレベルまでに必要な経験値量
    // =========================================================
    /// <summary>
    /// 現在のレベルから次のレベルに上がるために必要な経験値量を返す。
    /// </summary>
    /// <returns>次レベルまでに必要な経験値</returns>
    public int GetExpToNextLevel()
    {
        return GetTotalExpForLevel(level + 1) - GetTotalExpForLevel(level);
    }

    // =========================================================
    // 経験値の追加処理（UIやエサやり時に使用）
    // =========================================================
    /// <summary>
    /// 経験値を加算し、レベルを再計算する。
    /// エサやり・ミッション報酬などで使用。
    /// </summary>
    /// <param name="amount">獲得経験値量</param>
    public void AddExp(int amount)
    {
        totalExp += amount; // 累計経験値を増加
        CalculateLevel();   // レベルを再計算（自動更新）
    }
}