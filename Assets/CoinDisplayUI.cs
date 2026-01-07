using System.Collections;
using System.Collections.Generic;
using TMPro; // Assuming you want to use TextMeshPro for displaying coin count
using UnityEngine;

public class CoinDisplayUI : MonoBehaviour
{
    [SerializeField] private PlayerWallet playerWallet;
    [SerializeField] private TextMeshProUGUI coinText;

    void Start()
    {
        UpdateUI();
    }

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        var coinCount = playerWallet.money; // Assuming money is the coin count
        coinText.text = $"×{coinCount}"; 
    }
}
