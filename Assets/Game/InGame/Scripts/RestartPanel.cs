using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // これを忘れずに！

public class RestartPanel : MonoBehaviour
{

    // パネルを表示するための関数
    private void Start()
    {
        // パネルを非表示にする
        gameObject.SetActive(false);
    }

    // GameSceneをロードする関数
    public void LoadGameScene()
    {
        SoundManager.Instance.ToggleBGM(true); // BGMを再生する
        Time.timeScale = 1f; // 忘れずにリセット
        SceneManager.LoadScene("GameScene");
    }

    // TitleSceneをロードする関数
    public void LoadTitleScene()
    {
        SoundManager.Instance.ToggleBGM(true); // BGMを再生する
        Time.timeScale = 1f; // 忘れずにリセット
        SceneManager.LoadScene("TitleScene");
    }
}
