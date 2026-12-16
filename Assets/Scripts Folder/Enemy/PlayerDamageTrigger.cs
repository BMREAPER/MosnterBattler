using Unity.Netcode;
using UnityEngine;

public class PlayerDamageTrigger : NetworkBehaviour
{
    float damageAmount = 10f; // Amount of damage to apply to the player
    float cooldownTime = 1f; // Cooldown time in seconds
    bool canDamage = true; // Flag to track if damage can be applied

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(canDamage == false)
        {
            Invoke("ResetDamage", cooldownTime); // Reset the damage flag after the cooldown time
        }

    }

    public void Initalize(float mobDamage, float attackCooldown)
    {
        damageAmount = mobDamage;
        cooldownTime = attackCooldown;
    }

    void ResetDamage()
    {
        canDamage = true; // Reset the flag to allow damage again
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();
            if (player != null && canDamage)
            {
                player.GetPlayerHealth().takeDamage(damageAmount, OwnerClientId); // Adjust the damage value as needed
                player.GetPlayerAudioManager().PlayTakeDamageSound(); // Play the damage sound
                canDamage = false; // Set the flag to false to prevent immediate re-damage

            }
        }
    }
}
