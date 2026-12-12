using UnityEngine;

public class AmmoBox : MonoBehaviour, InteractInterface
{
    public int ammoAmount = 30;
    public int MaxAmmoCost = 5;

    public int AssultAmmoCost = 0;
    public int ShotgunAmmoCost = 0;
    public int lightAmmoCost = 0;
    public int ArrowsCost = 0;
    public int ThrowingKnivesCost = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(Player player)
    {
        if(GameManager.gameInstance.GetScore() < GetCost(player))
        {
            GameManager.gameInstance.DisplayMessage("Not enough money to buy ammo");
            return;
        }
        else
            player.GetPlayerWeapons().AddAmmo(player.GetPlayerWeapons().GetWeapon().ammoType, ammoAmount);
    }

    public void Interact2(Player player)
    {
        // This method can be used for a secondary interaction if needed
        if (GameManager.gameInstance.GetScore() < MaxAmmoCost)
        {
            GameManager.gameInstance.DisplayMessage("Not enough money to buy max ammo");
            return;
        }
        else
        {
            player.GetPlayerWeapons().maxAmmo();
        }
    }

    public int GetCost(Player player)
    {
        if (player.GetPlayerWeapons().GetWeapon().ammoType == AmmoType.AssultAmmo)
        {
            return AssultAmmoCost;
        }
        else if (player.GetPlayerWeapons().GetWeapon().ammoType == AmmoType.ShotgunAmmo)
        {
            return ShotgunAmmoCost;
        }
        else if (player.GetPlayerWeapons().GetWeapon().ammoType == AmmoType.lightAmmo)
        {
            return lightAmmoCost;
        }
        else if (player.GetPlayerWeapons().GetWeapon().ammoType == AmmoType.Arrows)
        {
            return ArrowsCost;
        }
        else if (player.GetPlayerWeapons().GetWeapon().ammoType == AmmoType.ThrowingKnives)
        {
            return ThrowingKnivesCost;
        }
        else
        {
            return 0;
        }
    }
}
