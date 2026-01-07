using UnityEngine;
using TMPro;

public class MoneyDisplay : MonoBehaviour
{
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private TextMeshProUGUI moneyText;

    private void Update()
    {
        moneyText.text = wallet.money.ToString();
    }
}