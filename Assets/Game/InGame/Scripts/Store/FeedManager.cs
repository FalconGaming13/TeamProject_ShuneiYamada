using UnityEngine;

public class FeedManager : MonoBehaviour
{
    private GameObject player;

    void Start()
    {
        player = GameObject.Find("Player");
    }

    void Update()
    {
        EntryStore();
    }

    /// <summary>
    /// プレイヤーが付近に来た時にtrueを返す
    /// </summary>
    bool CheckPlayer(float range)
    {
        if (this.transform.position.x - range < player.transform.position.x && player.transform.position.x < this.transform.position.x + range &&
           this.transform.position.y - range < player.transform.position.y && player.transform.position.y < this.transform.position.y + range)
        {
            return true;
        }
        return false;
    }

    void EntryStore()
    {
        if (CheckPlayer(8) == true && Input.GetKeyDown(KeyCode.F))
        {
            FadeAnimationSceneManager.Instance.LoadScene("FeedScene", 1);
        }
    }
}
