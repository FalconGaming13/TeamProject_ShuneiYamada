using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 各クリスタル（鉱石）の基本情報を保持するデータクラス。
/// ScriptableObjectとして作成することで、
/// プログラムに依存せずデータベース的に扱うことができる。
/// </summary>
[CreateAssetMenu(fileName = "NewCrystal", menuName = "Data/Crystal")]
public class CrystalData : ScriptableObject
{
    /// <summary>
    /// クリスタルのレアリティ（希少度）
    /// </summary>
    public enum CrystalRarity
    {
        Normal,     // 通常
        Rare,       // レア
        SuperRare   // スーパーレア
    }

    [Header("基本情報")]
    public string crystalName;     // クリスタルの名前（UI表示用）
    public Sprite icon;            // クリスタルのアイコン画像（UI・インベントリ表示に使用）
    public int value;              // クリスタルが持つ経験値または価値（レベルアップ用）

    [TextArea(2, 4)]
    public string description;     // クリスタルの説明文（ツールチップや図鑑などに表示）

    [Header("追加情報")]
    public CrystalRarity rarity;   // レアリティ（UI装飾やドロップ確率調整に利用）
}
