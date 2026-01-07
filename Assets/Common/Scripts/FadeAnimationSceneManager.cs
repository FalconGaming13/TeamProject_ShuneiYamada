using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// フェードイン・アウト演出付きでシーン遷移を行うシーンマネージャー
/// </summary>
public class FadeAnimationSceneManager : SingletonMonoBehaviour<FadeAnimationSceneManager>
{
    private GameObject canvas;
    private Image _i;

    [Header("フェード設定")]
    public bool FadeIn = true;   // 開始時フェードインするか
    public float interval = 1f;  // フェードにかける秒数
    public bool FadeOut = true;  // シーン遷移時にフェードアウトするか

    // 内部制御用
    private string nextSceneName;
    private float fadeTime;
    private float timer;
    private bool isFadingIn;
    private bool isFadingOut;
    private bool shouldFadeOut;

    private void Start()
    {
        // Canvas の子にする（RectTransformの警告対策）
        canvas = GameObject.Find("Canvas_Popup");
        if (transform.parent != null)
            transform.SetParent(null);
        transform.SetParent(canvas.transform, false);
        transform.localPosition = Vector3.zero;

        // Image取得（黒フェード）
        _i = GetComponent<Image>();
        _i.color = FadeIn ? new Color32(0, 0, 0, 255) : new Color32(0, 0, 0, 0);

        // 初期状態
        timer = 0f;
        isFadingIn = FadeIn;
        transform.localScale = FadeIn ? Vector3.one : Vector3.zero;
    }

    private void Update()
    {
        // フェードイン演出
        if (isFadingIn)
            FadeInAnimation();

        // フェードアウト演出
        if (shouldFadeOut && !isFadingIn)
            FadeOutAnimation(nextSceneName, fadeTime);
    }

    /// <summary>
    /// フェードイン処理（暗→明）
    /// </summary>
    private void FadeInAnimation()
    {
        transform.localScale = Vector3.one;
        timer += Time.deltaTime;

        float alpha = Mathf.Clamp01(1f - (timer / interval));
        _i.color = new Color(0, 0, 0, alpha);

        if (timer >= interval)
        {
            transform.localScale = Vector3.zero;
            isFadingIn = false;
            timer = 0f;
        }
    }

    /// <summary>
    /// フェードアウト処理（明→暗）＋シーン遷移
    /// </summary>
    private void FadeOutAnimation(string sceneName, float duration)
    {
        transform.localScale = Vector3.one;
        timer += Time.deltaTime;

        float alpha = Mathf.Clamp01(timer / duration);
        _i.color = new Color(0, 0, 0, alpha);

        if (timer >= duration)
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    /// <summary>
    /// 指定秒数でフェードアウトしてシーンをロード
    /// </summary>
    /// <param name="sceneName">遷移先シーン名</param>
    /// <param name="duration">フェード時間</param>
    public void LoadScene(string sceneName, float duration)
    {
        // シーンが存在するか確認
        if (SceneUtility.GetBuildIndexByScenePath(sceneName) == -1)
        {
            Debug.LogError($"【FadeSceneManager】{sceneName} は存在しないシーンです。");
            return;
        }

        nextSceneName = sceneName;
        fadeTime = duration;
        shouldFadeOut = true;
    }
}
