using UnityEngine;
using UnityEngine.UI;

public class ClickManager : MonoBehaviour
{

    public GameObject SelectPanel;

    public Toggle _tg;

    public static bool setStage;

    public void StartOnClick()
    {
        SoundManager.Instance.PlaySE(0);
        SelectPanel.SetActive(true);
    }

    public void CloseSelectPanel()
    {
        SoundManager.Instance.PlaySE(0);
        SelectPanel.SetActive(false);
    }

    public void CreateStage()
    {
        setStage = true;
        FadeAnimationSceneManager.Instance.LoadScene("GameScene", 1);
    }

    public void LoadStage()
    {
        SoundManager.Instance.ToggleBGM(true); // BGMを再生する
        setStage = false;
        FadeAnimationSceneManager.Instance.LoadScene("GameScene", 1);
    }

    public void SettingOnClick()
    {
        //SettingPanel.SetActive(true);
    }

    public void QuitOnClick()
    {
        Application.Quit();
    }

    public void CloseOnClcik()
    {
        //SettingPanel.SetActive(false);
    }
}
