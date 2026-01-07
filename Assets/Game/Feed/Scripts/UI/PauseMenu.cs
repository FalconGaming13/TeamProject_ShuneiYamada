using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// ポーズメニューの開閉と操作を管理するクラス。
/// Escキーで開閉し、ポーズ中は時間を停止する。
/// UIボタン経由でタイトル遷移・再開・終了処理も担当する。
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [Header("ポーズメニューのUI")]
    public GameObject pauseUI;  // ポーズ時に表示するUIパネル

    private bool isPaused = false; // 現在ポーズ中かどうかを判定

    // =========================================================
    // 初期化処理
    // =========================================================
    private void Start()
    {
        pauseUI.SetActive(false); // 起動時は非表示
        isPaused = false;
    }

    // =========================================================
    // 毎フレーム更新処理
    // =========================================================
    private void Update()
    {
        // Escキーでポーズ／解除を切り替え
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Debug.Log("[PauseMenu] ESCキーが押されました");

            if (isPaused)
                Resume(); // ポーズ中なら再開
            else
                Pause();  // 通常時ならポーズ
        }
    }

    // =========================================================
    // ポーズ解除
    // =========================================================
    /// <summary>
    /// ポーズを解除してゲームを再開する。
    /// </summary>
    public void Resume()
    {
        pauseUI.SetActive(false); // UIを閉じる
        Time.timeScale = 1f;      // 時間を通常に戻す
        isPaused = false;
    }

    // =========================================================
    // ポーズ開始
    // =========================================================
    /// <summary>
    /// ゲームを一時停止し、ポーズUIを表示する。
    /// </summary>
    public void Pause()
    {
        pauseUI.SetActive(true);  // UIを表示
        Time.timeScale = 0f;      // ゲーム内時間を停止
        isPaused = true;
    }

    // =========================================================
    // タイトルへ戻る
    // =========================================================
    /// <summary>
    /// ゲームを再開してからタイトルシーンに遷移する。
    /// </summary>
    public void GoToTitle()
    {
        Time.timeScale = 1f; // シーン切り替え前に必ず再開
        SceneManager.LoadScene("TitleScene");
    }

    // =========================================================
    // ゲームシーンへ再スタート
    // =========================================================
    /// <summary>
    /// ゲームを再開し、ゲームシーンを再読み込みする。
    /// </summary>
    public void GoToGameScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameScene");
    }

    // =========================================================
    // ゲーム終了
    // =========================================================
    /// <summary>
    /// アプリケーションを終了する。
    /// エディタ上では動作しない（ビルド後のみ有効）。
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
    }
}
