using System.Linq;
using UnityEngine;
using TMPro;
using static CrystalData;

public class CrystalInventoryUI : MonoBehaviour
{
    [SerializeField] private CrystalPouch crystalPouch;

    [SerializeField] private TextMeshProUGUI normalText;
    [SerializeField] private TextMeshProUGUI rareText;
    [SerializeField] private TextMeshProUGUI superRareText;

    void Start()
    {
        UpdateUI();
    }

    private void Update()
    {
        // UIを更新するために、毎フレームUpdateUIを呼び出す
        UpdateUI();
    }
    public void UpdateUI()
    {
        var rarityCounts = crystalPouch.GetRarityCounts();

        rarityCounts.TryGetValue(CrystalRarity.Normal, out int normalCount);
        rarityCounts.TryGetValue(CrystalRarity.Rare, out int rareCount);
        rarityCounts.TryGetValue(CrystalRarity.SuperRare, out int superRareCount);

        normalText.text = $"×{normalCount}";
        rareText.text = $"×{rareCount}";
        superRareText.text = $"×{superRareCount}";
    }
}