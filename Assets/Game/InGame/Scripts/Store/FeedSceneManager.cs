using UnityEngine;

public class FeedSceneManager : MonoBehaviour
{
    [SerializeField] private GameObject fKey;
    private GameObject player;

    private void Start()
    {
        fKey.SetActive(false);
        player = GameObject.Find("Player");
    }

    private void Update()
    {
        Vector2 playerPos = player.transform.position;

        if (this.transform.position.x - 10 < playerPos.x && playerPos.x < this.transform.position.x + 10)
            if (Input.GetKeyDown(KeyCode.F))
                FadeAnimationSceneManager.Instance.LoadScene("FeedScene", 1);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            fKey.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            fKey.SetActive(false);
        }
    }
}
