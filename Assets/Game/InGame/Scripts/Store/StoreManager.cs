using UnityEngine;

public class StoreManager : MonoBehaviour
{
    [SerializeField] private GameObject fKey;

    private void Start()
    {
        fKey.SetActive(false);
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            fKey.SetActive(true);

            if (Input.GetKeyDown(KeyCode.F))
            {
                FadeAnimationSceneManager.Instance.LoadScene("ShopScene", 1);
            }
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