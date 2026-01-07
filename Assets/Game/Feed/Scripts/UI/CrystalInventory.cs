using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CrystalInventory : MonoBehaviour
{
    // インベントリをシングルトンとして作成
    public static CrystalInventory Instance;

    // ゲットした鉱石を格納するリスト
    public List<CrystalData> crystals = new List<CrystalData>();

    // インベントリの初期化
    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    // アイテムを追加する
    public void AddItem(CrystalData crystal)
    {
        crystals.Add(crystal);
        Debug.Log("鉱石を追加しました。");
    }

    // アイテムを削除する
    public void RemoveItem(CrystalData crystal)
    {
        if (crystals.Contains(crystal))
        {
            crystals.Remove(crystal);
            Debug.Log("鉱石を削除しました。");
        }
        else
        {
            Debug.Log("その鉱石はインベントリにありません。");
        }
    }

    // アイテムの種類と個数を取得するメソッド
    public Dictionary<CrystalData, int> GetCrystalCounts()
    {
        Dictionary<CrystalData, int> counts = new Dictionary<CrystalData, int>();
        foreach (var crystal in crystals)
        {
            if (counts.ContainsKey(crystal))
                counts[crystal]++;
            else
                counts[crystal] = 1;
        }
        return counts;
    }
}
