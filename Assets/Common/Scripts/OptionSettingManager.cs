using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OptionSettingManager : MonoBehaviour
{
    //　アタッチするオブジェクトの参照
    [Header("スライダー（音量調整）")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider seSlider;
    [Header("ボタン（閉じる・ウィンドウモード切替")]
    [SerializeField] private Button closeButton;
    [SerializeField] private TMP_Text modeText;
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;

    // グラフィック設定で必要な変数
    private enum ScreenMode { Windowed, Fullscreen }
    private ScreenMode currentScreenMode;

    private void Start()
    {
        // 初期値をSoundManagerから取得してUIに反映
        float bgmVol = SoundManager.Instance.bgmSource.volume;
        float seVol = SoundManager.Instance.seSource.volume;

        bgmSlider.value = bgmVol;
        seSlider.value = seVol;

        // スライダーとトグルのイベント登録
        bgmSlider.onValueChanged.AddListener(OnBGMVolumeChanged);
        seSlider.onValueChanged.AddListener(OnseVolumeChanged);

        // スクリーンモードの初期化
        currentScreenMode = Screen.fullScreen ? ScreenMode.Fullscreen : ScreenMode.Windowed;
        UpdateScreenModeText();

        // グラフィックモードの選択ボタンにイベント登録
        leftButton.onClick.AddListener(ToggleScreenMode);
        rightButton.onClick.AddListener(ToggleScreenMode);

        // 閉じるボタンのイベント登録
        closeButton.onClick.AddListener(() => SetChildrenActive(false));

        // 子オブジェクトを非表示にする
        SetChildrenActive(false);
    }

    private void OnBGMVolumeChanged(float volume)
    {
        SoundManager.Instance.SetBGMVolume(volume);
    }

    private void OnseVolumeChanged(float volume)
    {
        SoundManager.Instance.SetSEVolume(volume);
    }

    public void SetChildrenActive(bool isActive)
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(isActive);
        }
    }

    private void ToggleScreenMode()
    {
        SoundManager.Instance.PlaySE(0); // ボタン押下音
        currentScreenMode = (currentScreenMode == ScreenMode.Fullscreen) ? ScreenMode.Windowed : ScreenMode.Fullscreen;
        Screen.fullScreen = (currentScreenMode == ScreenMode.Fullscreen);
        UpdateScreenModeText();
    }

    private void UpdateScreenModeText()
    {
        modeText.text = (currentScreenMode == ScreenMode.Fullscreen) ? "フルスクリーン" : "ウィンドウ";
    }
}
