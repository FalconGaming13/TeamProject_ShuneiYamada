using UnityEngine;

/// <summary>
/// ステージの生成と管理を行うクラス
/// </summary>
public class StageManager : MonoBehaviour
{
    private bool init = true;

    [Header("プレイヤーとスポーン関係")]
    public GameObject player;
    public GameObject spornPoint;

    private Vector2 playerPos;
    private int spornPointPos;

    [Header("背景オブジェクト")]
    public GameObject[] BackGround;

    [Header("ステージ構成")]
    public GameObject[] stage;

    // ステージデータ
    private const int maxStageNo_x = 60;
    private const int maxStageNo_y = 12;
    private int[,] stageNo = new int[maxStageNo_x, maxStageNo_y];
    private bool[,] stageFlag = new bool[maxStageNo_x, maxStageNo_y];
    private GameObject[,] stagePrefab = new GameObject[maxStageNo_x, maxStageNo_y];

    // バイオームデータ
    private const int maxBiome = 3;
    private int[] biome = new int[maxBiome];

    private int maxStageFlaver;

    void Start()
    {
        //ClickManager.setStage = true; // ←強制的に初期化
        init = ClickManager.setStage;
        maxStageFlaver = stage.Length;

        // スポーン地点を決定
        if (init)
        {
            spornPointPos = Random.Range(0, maxStageNo_x);
            PlayerPrefs.SetInt("SpornPointPos", spornPointPos);
        }
        else
        {
            spornPointPos = PlayerPrefs.GetInt("SpornPointPos", -1);
            if (spornPointPos == -1)
                Debug.LogError("スポーン地点生成でエラーが発生しました。");
        }

        // スポーン地点とプレイヤー配置
        Instantiate(spornPoint, new Vector2(spornPointPos * 82 + 41, 28.5f), Quaternion.identity);
        player.transform.position = new Vector2(spornPointPos * 82 - 19, 35f);

        // バイオームの決定
        if (init) SetBiome();
        else GetBiome();

        ProduceBiome();

        // ステージの初期化
        for (int x = 0; x < maxStageNo_x; x++)
        {
            for (int y = 0; y < maxStageNo_y; y++)
            {
                if (init) SetStage(x, y);
                else GetStage(x, y);
            }
        }
    }

    void Update()
    {
        playerPos = player.transform.position;
        RangeStageProducer(2);

        SetStoneStatus();
    }

    /// <summary>
    /// プレイヤーの周囲のみステージをアクティブにする
    /// </summary>
    void RangeStageProducer(int stageRange)
    {
        for (int x = 0; x < maxStageNo_x; x++)
        {
            for (int y = 0; y < maxStageNo_y; y++)
            {
                float stageX = x * 82 + 41;
                float stageY = -y * 57;

                bool inRange =
                    playerPos.x - (82 * stageRange) < stageX && stageX < playerPos.x + (82 * stageRange) &&
                    playerPos.y - (57 * stageRange) < stageY && stageY < playerPos.y + (57 * stageRange);

                if (inRange)
                {
                    if (!stageFlag[x, y])
                    {
                        ProduceStage(x, y);
                        stageFlag[x, y] = true;
                    }
                    else
                    {
                        stagePrefab[x, y].SetActive(true);
                    }
                }
                else if (stageFlag[x, y])
                {
                    stagePrefab[x, y].SetActive(false);
                }
            }
        }
    }

    /// <summary>
    /// 指定位置にステージオブジェクトを生成
    /// </summary>
    void ProduceStage(int x, int y)
    {
        Vector2 pos = new Vector2(x * 82 + 41, -y * 57);
        stagePrefab[x, y] = Instantiate(stage[stageNo[x, y]], pos, Quaternion.identity);
    }

    void SetStage(int x, int y)
    {
        do
        {
            stageNo[x, y] = Random.Range(0, maxStageFlaver);
        } while ((y == 0 && stageNo[x, y] == 10) ||
                 (y == maxStageNo_y - 1 && (stageNo[x, y] == 1 || stageNo[x, y] == 2 || stageNo[x, y] == 4 || stageNo[x, y] == 7)));

        if (spornPointPos == x && y == 0)
            stageNo[x, y] = 10;

        PlayerPrefs.SetInt($"Stage{x}{y}", stageNo[x, y]);
    }

    void GetStage(int x, int y)
    {
        stageNo[x, y] = PlayerPrefs.GetInt($"Stage{x}{y}", -1);

        if (stageNo[x, y] == -1)
            Debug.LogError("ステージ生成でエラーが発生しました。");
    }

    /// <summary>
    /// バイオームの背景をセット
    /// </summary>
    void ProduceBiome()
    {
        for (int i = 0; i < BackGround.Length; i++)
        {
            GameObject background = null;
            background = BackGround[i];

            if (background != null)
            {
                for (int j = 0; j < 5; j++)
                {
                    float x = 164 + (1635 * (biome[i] - 1)) + j * 327;
                    Instantiate(background, new Vector2(x, -85.5f), Quaternion.identity);
                }
            }
        }
    }

    void SetBiome()
    {
        for (int i = 0; i < maxBiome; i++)
        {
            bool reload;
            do
            {
                reload = false;
                biome[i] = Random.Range(1, maxBiome + 1);
                for (int j = 0; j < i; j++)
                {
                    if (biome[i] == biome[j]) reload = true;
                }
            } while (reload);

            PlayerPrefs.SetInt($"Biome{i}", biome[i]);
        }
    }

    void GetBiome()
    {
        for (int i = 0; i < maxBiome; i++)
        {
            biome[i] = PlayerPrefs.GetInt($"Biome{i}", 0);
        }
    }

    /// <summary>
    /// 岩が壊れるものかどうかを決める
    /// </summary>
    void SetStoneStatus()
    {
        GameObject[] stage = GameObject.FindGameObjectsWithTag("Stage");
        Debug.Log(stage.Length);

        for (int i = 0; i < stage.Length; i++)
        {
            if (stage[i].transform.position.y == -627)
            {
                for (int j = 0; j < stage[i].transform.childCount; j++)
                {
                    if (stage[i].transform.GetChild(j).tag == "Floor")
                        stage[i].transform.GetChild(j).gameObject.layer = 2;
                }
            }
        }
    }
}
