using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// シーン全体を管理し、
/// プレイヤーの所持クリスタル情報（CrystalPouch）をもとに
/// インベントリUIを動的に生成・更新するコントローラー。
/// </summary>
public class SceneController : MonoBehaviour
{
    [Header("参照設定")]
    [SerializeField] private CrystalPouch crystalPouch;         // 所持クリスタルのデータを管理するScriptableObject
    [SerializeField] private GameObject InventryUI;     // 各クリスタル表示用のUIプレハブ
    [SerializeField] private Transform contentParent;           // UIを並べる親オブジェクト（ScrollViewのContentなど）

    // =========================================================
    // シーン開始時の初期化処理
    // =========================================================
    private void Start()
    {
        // 現在の所持クリスタルに基づいてUIを生成
        GenerateInventoryUI();

        // BGMを再生（SoundManager経由）
        SoundManager.Instance.PlayBGM(2);
    }

    // =========================================================
    // インベントリUIを生成・更新する処理
    // =========================================================
    public void GenerateInventoryUI()
    {
        // --- ① 所持クリスタル情報を取得 ---
        // CrystalData（クリスタルの種類）ごとに所持数をまとめたDictionaryを取得
        Dictionary<CrystalData, int> crystalCounts = crystalPouch.GetCrystalCounts();

        // --- ② 既存のUIを一旦すべて削除 ---
        foreach (Transform child in contentParent)
        {
            Destroy(child.gameObject);
        }

        // --- ③ 新しいUI要素を生成 ---
        foreach (var pair in crystalCounts)
        {
            CrystalData data = pair.Key;  // クリスタルの種類
            int count = pair.Value;       // 所持数

            // UIプレハブを生成してScrollView内に配置
            GameObject itemObj = Instantiate(InventryUI, contentParent);

            // --- UI情報のセットアップ ---
            InventryUI ui = itemObj.GetComponent<InventryUI>();
            ui.Setup(data, count); // 種類と数を表示用に設定

            // --- クリスタルホバー情報の登録（ツールチップなど） ---
            CrystalHoverInfo hoverInfo = itemObj.GetComponent<CrystalHoverInfo>();
            if (hoverInfo != null)
            {
                hoverInfo.SetData(data);
            }
            else
            {
                Debug.LogError("CrystalHoverInfo が見つかりません: " + itemObj.name);
            }
        }
    }
}
