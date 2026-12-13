using System.Collections;
using UnityEngine;

public class AiHealth : MonoBehaviour, Idamage
{

    [Header("Damage Flash Settings")]
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;

    private Renderer enemyRenderer;
    private Color originalColor;

    [Header("Enemy Stats")]
    private float currentHealth;
    private float currentSpeed;
    private EnemyAI npc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    
        if (GameManager.gameInstance.GetRoundCount() > 0)
        {
            currentHealth = npc.data.maxHealth * (1.1f * GameManager.gameInstance.GetRoundCount());
            currentSpeed = npc.data.moveSpeed * (1.008f * GameManager.gameInstance.GetRoundCount());
        }
        else
        {
            currentHealth = npc.data.maxHealth;
            currentSpeed = npc.data.moveSpeed;
        }

        enemyRenderer = GetComponent<Renderer>();

        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetNPC(EnemyAI npc)
    {
     this.npc = npc;
    }

    public void takeDamage(float amount)
    {
        currentHealth -= amount;

        StartCoroutine(DamageFlash());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator DamageFlash()
    {
        if (enemyRenderer == null)
            yield break;

        enemyRenderer.material.color = damageColor;

        yield return new WaitForSeconds(flashDuration);

        enemyRenderer.material.color = originalColor;
    }

    public float GetHealth()
    {
        return currentHealth;
    }

    public void CutSpeed(float duration, float strength)
    {
        currentSpeed -= strength;
        Invoke(nameof(ResetSpeed), duration);
    }

    public void TickDamage(float duration, float amountPerTick, float tickRate)
    {
        StartCoroutine(ApplyTickDamage(duration, amountPerTick, tickRate));
    }

    private void ResetSpeed()
    {
        currentSpeed = npc.data.moveSpeed;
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

    void Die()
    {
        if (GameManager.gameInstance != null)
        {
            GameManager.gameInstance.AddScore(npc.data.points);
        }
        Debug.Log(npc.data.enemyName + " died");
        Destroy(gameObject);
    }
}
