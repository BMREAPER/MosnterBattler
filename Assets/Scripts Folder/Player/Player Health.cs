using System;
using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class PlayerHealth : NetworkBehaviour, Idamage
{
    [Header("Player Stats")]
    [SerializeField] float maxHealth = 100f;
    float currentHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void AddHealth(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    // Implementing the Idamage interface methods
    public void takeDamage(float amountOfDamageTaken, ulong attackerClientId)
    {
        if (!IsServer) return;

        currentHealth -= amountOfDamageTaken;


        if(currentHealth <= 0)
        {
            currentHealth = 0;
            // Handle player death here (e.g., trigger death animation, reload scene, etc.)
            Debug.Log("Player has died.");
        }
    }

    public float GetHealth()
    {
        return currentHealth;
    }

    public void CutSpeed(float duration, float strength)
    {

    }

    public void TickDamage(float duration, float amountPerTick, float tickRate)
    {
        StartCoroutine(ApplyTickDamage(duration, amountPerTick, tickRate));
    }

    private void ResetSpeed()
    {

    }

    private IEnumerator ApplyTickDamage(float duration, float amountPerTick, float tickRate)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            takeDamage(amountPerTick, OwnerClientId);
            elapsed += tickRate;
            yield return new WaitForSeconds(tickRate);
        }
    }
}
