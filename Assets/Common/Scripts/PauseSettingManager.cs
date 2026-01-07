using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // タイトル遷移に必要
using UnityEngine.UI;

public class PauseSettingManager : MonoBehaviour
{
    [Header("UI要素")]
    [SerializeField] private Button closeButton;
    [SerializeField] private Button titleButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private OptionSettingManager optionPanel;

    private bool isPaused = false;

    void Start()
    {
        // 子オブジェクトを非表示にする
        SetChildrenActive(false);

        // ボタンのクリックイベントを設定
        closeButton.onClick.AddListener(ClosePauseMenu);
        titleButton.onClick.AddListener(GoToTitle);
        settingButton.onClick.AddListener(OpenOptionMenu);
    }

    void Update()
    {
        // Escキーでポーズ切り替え
        // もし子オブジェクトが表示されていない場合、ポーズを切り替える
        if (Input.GetKeyDown(KeyCode.Escape) && !isPaused)
        {
            isPaused = true;
            SetChildrenActive(true);
            Time.timeScale = 0f; // ゲームを一時停止
        }
    }

    // 子オブジェクトの表示切り替え
    private void SetChildrenActive(bool isActive)
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(isActive);
        }
    }

    // 「×ボタン」で閉じる
    private void ClosePauseMenu()
    {
        isPaused = false;
        SetChildrenActive(false);
        Time.timeScale = 1f;
    }

    // 「タイトルに戻る」
    private void GoToTitle()
    {
        Time.timeScale = 1f; // 忘れずにリセット
        SceneManager.LoadScene("TitleScene"); // タイトルのシーン名に合わせて
    }

    private void OpenOptionMenu()
    {
        // Optionメニューを開く
        optionPanel.SetChildrenActive(true);
    }
}
