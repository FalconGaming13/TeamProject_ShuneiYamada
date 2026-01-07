using UnityEngine;

[CreateAssetMenu(fileName = "PlayerWallet", menuName = "Inventory/Create Player Wallet")]
public class PlayerWallet : ScriptableObject
{
    public int money = 1000;

    public bool Spend(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
            return true;
        }
        return false;
    }

    public void Add(int amount)
    {
        money += amount;
    }
}
