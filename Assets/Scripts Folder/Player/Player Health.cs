using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, Idamage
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
    public void takeDamage(float amountOfDamageTaken)
    {
        if (currentHealth - amountOfDamageTaken > 0)
        {
            currentHealth -= amountOfDamageTaken;
            //AudioManager.audioInstance.PlaySound(playerCamera.transform, aTakeDamage, 1f);
            Debug.Log("Player took damage: " + amountOfDamageTaken + ", Current Health: " + currentHealth);
        }

        else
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
            takeDamage(amountPerTick);
            elapsed += tickRate;
            yield return new WaitForSeconds(tickRate);
        }
    }
}
