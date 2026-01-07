using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// インベントリ内のクリスタルにマウスカーソルを重ねたとき、
/// 対応する情報ウィンドウ（CrystalInfoUI）を表示・非表示にするクラス。
/// </summary>
public class CrystalHoverInfo : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private CrystalData crystalData; // このUI要素に対応するクリスタルデータ

    // =========================================================
    // ホバー開始（マウスが乗った瞬間）
    // =========================================================
    /// <summary>
    /// マウスカーソルがこのUI上に入った時に呼ばれる。
    /// CrystalInfoUIに対して、対応するデータを渡して情報を表示する。
    /// </summary>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (crystalData != null)
            CrystalInfoUI.Instance.ShowInfo(crystalData);
    }

    // =========================================================
    // ホバー終了（マウスが離れた瞬間）
    // =========================================================
    /// <summary>
    /// マウスカーソルがこのUI上から離れた時に呼ばれる。
    /// 情報ウィンドウを非表示にする。
    /// </summary>
    public void OnPointerExit(PointerEventData eventData)
    {
        CrystalInfoUI.Instance.HideInfo();
    }

    // =========================================================
    // 外部からデータをセット（SceneControllerなどで呼ばれる）
    // =========================================================
    /// <summary>
    /// このUIがどのクリスタルを示すかを設定する。
    /// </summary>
    /// <param name="data">このスロットに対応するクリスタルのデータ</param>
    public void SetData(CrystalData data)
    {
        crystalData = data;
    }
}
