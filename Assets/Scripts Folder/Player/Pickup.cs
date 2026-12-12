using UnityEngine;

public enum PickupType
{
    Weapon,
    Health,
    Ammo,
    Ability
}


public class Pickup : MonoBehaviour, InteractInterface
{
    public PickupType pickupType;
    [SerializeField] public Weapon weapon;
    public int healthAmount;
    public int ammoAmount;
    public int cost;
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
        if(pickupType == PickupType.Weapon)
        {
            if(GameManager.gameInstance.GetScore() < cost)
            {
                GameManager.gameInstance.DisplayMessage("Not enough score to pick up the weapon.");
                Debug.Log("Not enough score to pick up the weapon.");
                return;
            }
            else
            {
                GameManager.gameInstance.AddScore(-cost);
                player.GetPlayerWeapons().addWeapon(weapon);
                Debug.Log("Picked up a weapon!");
                Destroy(gameObject);
            }
            
        }
        else if(pickupType == PickupType.Health)
        {
            Debug.Log("Picked up health!");
        }
        else if(pickupType == PickupType.Ammo)
        {
            Debug.Log("Picked up ammo!");
        }
        else if(pickupType == PickupType.Ability)
        {
            Debug.Log("Picked up an ability!");
        }

    }

    public void Interact2(Player player)
    {
        // This method can be used for a secondary interaction if needed
        Debug.Log("Secondary interaction with the pickup");
    }

    public void setCost(int cost)
    {
        this.cost = cost;
    }
}
