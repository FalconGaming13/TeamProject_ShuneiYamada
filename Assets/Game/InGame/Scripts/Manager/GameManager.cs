using UnityEngine;

public class GameManager : SingletonMonoBehaviour<GameManager>
{
    public float mydeltaTime;

    public bool stop;

    [SerializeField] private GameObject restartPanel;

    bool isGameOver;

    private void Start()
    {
        stop = false;
        SoundManager.Instance.PlayBGM(3);
        isGameOver = false;
    }

    void Update()
    {
        mydeltaTime = Time.deltaTime;
        CheckHp();
    }

    private void CheckHp()
    {
        if (HPManager.Instance.Hp <= 0 && !isGameOver)
        {
            isGameOver = true;
            SoundManager.Instance.ToggleBGM(false);
            SoundManager.Instance.PlaySE(22); // ここが1回だけ再生される
            restartPanel.SetActive(true);
        }
    }
}
