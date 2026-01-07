using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// チビ（キャラクター）のレベル情報と経験値をUIに反映するクラス。
/// ChibiDataから現在レベル・経験値を取得し、
/// TextMeshProとSliderを更新して表示を管理する。
/// </summary>
public class LevelUIController : MonoBehaviour
{
    [Header("参照データ")]
    [SerializeField] private ChibiData chibiData;     // チビのレベル・経験値情報を保持するデータ（ScriptableObject）

    [Header("UI要素")]
    [SerializeField] private TMP_Text levelText;      // 現在レベルを表示するTextMeshPro
    [SerializeField] private Slider expSlider;        // 経験値ゲージ（Slider）

    // =========================================================
    // 初期化処理
    // =========================================================
    private void Start()
    {
        // シーン開始時にUIを初期更新
        UpdateUI();
    }

    // =========================================================
    // UI更新処理（外部からも呼び出し可能）
    // =========================================================
    public void UpdateUI()
    {
        // 念のためレベル計算を再実行（Expが変化していた場合に備える）
        chibiData.CalculateLevel();

        // --- レベルテキスト更新 ---
        levelText.text = $"レベル {chibiData.level}";

        // --- 経験値スライダー更新 ---
        // 最大値 = 次のレベルまでに必要な経験値量
        expSlider.maxValue = chibiData.GetExpToNextLevel();

        // 現在値 = 現在のレベル内での経験値量
        expSlider.value = chibiData.GetCurrentLevelExp();
    }
}