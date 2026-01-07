using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EscapeButton : MonoBehaviour
{
    // ゲームシーンに戻る為の関数
    public void BackToGameScene()
    {
        Time.timeScale = 1f; // ゲームの時間を通常に戻す
        FadeAnimationSceneManager.Instance.LoadScene("GameScene", 1f);
    }
}
