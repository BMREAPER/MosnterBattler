using System.Collections;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyAI : MonoBehaviour, Idamage
{
    public enum AIState
    {
        Roam,
        Chase,
        Attack
    }

    public EnemyScriptable data;

    [SerializeField] UnityEngine.AI.NavMeshAgent agent;
    [SerializeField] Animator animator;
   



    [Header("Damage Flash Settings")]
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;

    private Renderer enemyRenderer;
    private Color originalColor;

    [Header("Enemy Stats")]
    private float currentHealth;
    private float currentSpeed;
 


    [Header("AI State")]
    private AIState currentState;
    bool isCivilian = false;
 
    bool canSeePlayer = false;
    public bool alwaysSeesPlayer = false;
  



    [SerializeField] AIMovement AIMovementControler;
    [SerializeField] AIICombat AICombatControler;

    void Start()
    {
        AIMovementControler.setNPC(this);

     

        enemyRenderer = GetComponent<Renderer>();

        AICombatControler.setNPC(this);
     
    

        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }

       


        if (GameManager.gameInstance.GetRoundCount() > 0)
        {
            currentHealth = data.maxHealth * (1.1f * GameManager.gameInstance.GetRoundCount());
            currentSpeed = data.moveSpeed * (1.008f * GameManager.gameInstance.GetRoundCount());
        }
        else
        {
            currentHealth = data.maxHealth;
            currentSpeed = data.moveSpeed;
        }
    
        isCivilian = data.isCivilian;
      

        if (animator != null && data.isRanged == true)
        {
            animator.speed = data.attackRate;
        }

    


    }

    void Update()
    {
 
    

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
        currentSpeed = data.moveSpeed;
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
            GameManager.gameInstance.AddScore(data.points);
        }
        Debug.Log(data.enemyName + " died");
        Destroy(gameObject);
    }

    void alert()
    {




    }


    public Animator GetAnimator()
    {
        return animator;
    }

    public AIMovement GetAIMovement()
    {
        return AIMovementControler;
    }
    public AIICombat GetAICombat()
    {
        return AICombatControler;
    }

    public void SetAIState(AIState newState)
    {
        currentState = newState;
    }

}
