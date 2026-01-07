using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// チビにクリスタルをドロップして食べさせる処理を担当するクラス。
/// EventSystemのOnDropイベントを利用して、
/// UIからドラッグされたアイテム（クリスタル）を受け取る。
/// </summary>
public class CrystalReceiver : MonoBehaviour, IDropHandler
{
    [Header("参照設定")]
    [SerializeField] private CrystalPouch crystalPouch;   // プレイヤーが所持しているクリスタルデータ（インベントリ管理）
    [SerializeField] private ChibiData chibiData;         // チビのレベル・経験値などのデータ
    [SerializeField] private Animator chibiAnimator;      // チビのアニメーション制御
    [SerializeField] private GameObject eye;              // チビの目（表情変化用）

    // =========================================================
    // 初期化処理
    // =========================================================
    private void Start()
    {
        // シーン開始時、目を表示状態にしておく
        eye.SetActive(true);
    }

    // =========================================================
    // 毎フレーム更新処理（チビのアニメーションに応じて目の表示を切り替える）
    // =========================================================
    private void Update()
    {
        // 現在または次のアニメーションが「ChibiEating」なら、目を非表示にする
        if (chibiAnimator.GetCurrentAnimatorStateInfo(0).IsName("ChibiEating") ||
            chibiAnimator.GetNextAnimatorStateInfo(0).IsName("ChibiEating"))
        {
            eye.SetActive(false);
        }
        else
        {
            // それ以外のアニメーション中は目を表示
            eye.SetActive(true);
        }
    }

    // =========================================================
    // ドロップイベント（UIからクリスタルをドロップされたときに呼ばれる）
    // =========================================================
    public void OnDrop(PointerEventData eventData)
    {
        // --- ① 食事アニメーションの再生・SEの再生 ---
        if (chibiAnimator != null)
        {
            chibiAnimator.SetTrigger("Eat");          // アニメーションに「Eat」トリガーを送る
            SoundManager.Instance.PlaySE(3);          // SEを再生（登録番号3番）
            EyeFollowMouseUI.SetDragging(false);      // ドラッグ状態を解除
        }

        // --- ② ドロップされたオブジェクトの取得 ---
        var item = eventData.pointerDrag?.GetComponentInParent<DraggableItem>();
        if (item == null || item.Crystal == null) return;  // 無効なドロップなら処理終了

        // --- ③ 経験値の付与処理 ---
        var crystal = item.Crystal;                  // ドロップされたクリスタル情報を取得
        chibiData.AddExp(crystal.value);             // クリスタルの価値分、チビに経験値を付与

        // --- ④ UIの更新 ---
        FindObjectOfType<LevelUIController>()?.UpdateUI(); // レベル・経験値UIを更新

        // --- ⑤ アイテム削除・インベントリ更新 ---
        item.DestroySelf();                          // ドラッグ中のアイテムを削除
        crystalPouch.RemoveItem(crystal);            // クリスタルをポーチから削除
        FindObjectOfType<SceneController>()?.GenerateInventoryUI(); // インベントリUIを再生成（見た目を更新）
    }
}
