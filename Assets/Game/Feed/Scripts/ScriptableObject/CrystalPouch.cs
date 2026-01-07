using System.Collections.Generic;
using UnityEngine;
using static CrystalData; // CrystalRarity列挙体などを直接参照可能にする

/// <summary>
/// プレイヤーのインベントリとして、所持しているクリスタル情報を管理するクラス。
/// ScriptableObjectとして作成されるため、シーンをまたいでもデータを保持できる。
/// </summary>
[CreateAssetMenu(fileName = "CrystalPouch", menuName = "Inventory/CrystalPouch")]
public class CrystalPouch : ScriptableObject
{
    [Header("所持クリスタル一覧")]
    public List<CrystalData> crystals = new(); // 所持中のクリスタルデータを格納（重複可）

    // =========================================================
    // アイテム追加処理
    // =========================================================
    /// <summary>
    /// インベントリに新しいクリスタルを追加する。
    /// </summary>
    /// <param name="crystal">追加するCrystalData</param>
    public void AddItem(CrystalData crystal)
    {
        crystals.Add(crystal);
        Debug.Log($"鉱石「{crystal.name}」を追加しました。");
    }

    // =========================================================
    // アイテム削除処理
    // =========================================================
    /// <summary>
    /// インベントリから指定したクリスタルを削除する。
    /// </summary>
    /// <param name="crystal">削除対象のCrystalData</param>
    public void RemoveItem(CrystalData crystal)
    {
        if (crystals.Contains(crystal))
        {
            crystals.Remove(crystal);
            Debug.Log($"鉱石「{crystal.name}」を削除しました。");
        }
        else
        {
            Debug.LogWarning($"削除対象の鉱石「{crystal.name}」はインベントリに存在しません。");
        }
    }

    // =========================================================
    // クリスタルの種類ごとの個数を取得
    // =========================================================
    /// <summary>
    /// 現在所持しているクリスタルの種類と個数をDictionaryで返す。
    /// </summary>
    /// <returns>CrystalDataをキー、所持数を値とするDictionary</returns>
    public Dictionary<CrystalData, int> GetCrystalCounts()
    {
        Dictionary<CrystalData, int> counts = new();

        foreach (var crystal in crystals)
        {
            if (counts.ContainsKey(crystal))
                counts[crystal]++;
            else
                counts[crystal] = 1;
        }

        return counts;
    }

    // =========================================================
    // レアリティごとの所持数を取得（UI集計用）
    // =========================================================
    /// <summary>
    /// CrystalRarity（レア度）ごとの所持数を集計して返す。
    /// 例：ノーマル5個、レア2個、エピック1個 … など。
    /// </summary>
    /// <returns>CrystalRarityをキー、所持数を値とするDictionary</returns>
    public Dictionary<CrystalRarity, int> GetRarityCounts()
    {
        Dictionary<CrystalRarity, int> rarityCounts = new();

        foreach (var crystal in crystals)
        {
            CrystalRarity rarity = crystal.rarity;

            if (rarityCounts.ContainsKey(rarity))
                rarityCounts[rarity]++;
            else
                rarityCounts[rarity] = 1;
        }

        return rarityCounts;
    }

    // =========================================================
    // インベントリ初期化処理
    // =========================================================
    /// <summary>
    /// インベントリ内の全クリスタルを削除（リセット）。
    /// </summary>
    public void Clear()
    {
        crystals.Clear();
        Debug.Log("インベントリをクリアしました。");
    }
}