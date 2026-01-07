using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// インベントリ上の1スロット（クリスタル1種）を表示・設定するクラス。
/// ScriptableObject（CrystalData）の情報をUIに反映し、
/// ドラッグ可能なアイテムとして初期化する。
/// </summary>
public class InventryUI : MonoBehaviour
{
    [Header("UI参照")]
    [SerializeField] private Image crystalImage;  // クリスタルのアイコン画像
    [SerializeField] private TMP_Text countText;  // 所持数を表示するテキスト

    // =========================================================
    // クリスタル情報をUIにセットアップする処理
    // =========================================================
    /// <summary>
    /// 指定されたクリスタルデータをUIに反映し、表示内容を更新する。
    /// </summary>
    /// <param name="data">表示したいクリスタルのデータ</param>
    /// <param name="count">そのクリスタルの所持数</param>
    public void Setup(CrystalData data, int count)
    {
        // --- アイコンと所持数を表示 ---
        crystalImage.sprite = data.icon;
        countText.text = $"×{count}";

        // --- ドラッグ処理との連携 ---
        // 同じGameObject上にあるDraggableItemコンポーネントにデータを渡す
        // これによりドラッグ時にどのクリスタルを掴んだかが分かる
        GetComponent<DraggableItem>()?.SetData(data);
    }
}