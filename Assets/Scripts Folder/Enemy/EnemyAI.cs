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
    [SerializeField] Transform[] AttackLocations;
    [SerializeField] PlayerDamageTrigger weapon;

    [Header("AI Visual Settings")]
    [SerializeField] float visionDistance = 15f;
    [SerializeField] float attackDistance = 2f;
    [SerializeField] LayerMask obstacleMask;
    [SerializeField] LayerMask playerMask;
    [SerializeField] Transform eyes;

    [Header("Damage Flash Settings")]
    [SerializeField] private Color damageColor = Color.red;
    [SerializeField] private float flashDuration = 0.1f;

    private Renderer enemyRenderer;
    private Color originalColor;

    [Header("Enemy Stats")]
    private float currentHealth;
    private float currentSpeed;
    private float aggroRange = 10f;
    Player target;

    [Header("AI State")]
    private AIState currentState;
    bool isCivilian = false;
    float nextAttack;
    float attackCooldown;
    bool canSeePlayer = false;
    public bool alwaysSeesPlayer = false;
    private bool isAttacking = false;

    DefenceObject DTarget;

    void Start()
    {

        target = FindObjectOfType<Player>();

        enemyRenderer = GetComponent<Renderer>();

        if (weapon != null)
        {
            weapon.Initalize(data.damage, 1f / data.attackRate);
        }

        if (enemyRenderer != null)
        {
            originalColor = enemyRenderer.material.color;
        }

        attackDistance = data.attackRange;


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
        attackCooldown = 1f / data.attackRate;

        if (animator != null && data.isRanged == true)
        {
            animator.speed = data.attackRate;
        }

        if (GameManager.gameInstance.GetGameMode() == GameMode.Defence)
        {
            DTarget = FindAnyObjectByType<DefenceObject>();

        }


    }

    void Update()
    {
        if (GameManager.gameInstance.GetGameMode() == GameMode.Survival) {
            if (alwaysSeesPlayer)
            {
                canSeePlayer = true;
            }
            else
                LookForPlayer();


            float distance = Vector3.Distance(transform.position, target.transform.position);

            if (distance < attackDistance)
            {
                attack(target);
            }
            else
            {
               chase();
            }




            if (agent.speed != currentSpeed)
            {
                agent.speed = currentSpeed;
            }
            if (animator != null)
                animator.SetFloat("Speed", agent.velocity.magnitude);
        }
        if (GameManager.gameInstance.GetGameMode() == GameMode.Defence)
        {
            float playerDistance = Vector3.Distance(transform.position, target.transform.position);
            float targetDistance = Vector3.Distance(transform.position, DTarget.transform.position);
            if (animator != null)
                animator.SetFloat("Speed", agent.velocity.magnitude);
            if (playerDistance <= aggroRange)
            {
                chase();
            }
            else if (targetDistance <= attackDistance)
            {
                attack(null, DTarget);
            }
            else
                TravelToTarget();
        }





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


    [ContextMenu("Survival Mode Actions")]

    void Roam()
    {
        if (canSeePlayer && !isCivilian)
            currentState = AIState.Chase;
    }

    void chase()
    {
        agent.SetDestination(target.transform.position);

        float distance = Vector3.Distance(transform.position, target.transform.position);

        if (!canSeePlayer)
        {
            if (GameManager.gameInstance.GetGameMode() == GameMode.Defence)
            {
                TravelToTarget();
            }
            else if (GameManager.gameInstance.GetGameMode() == GameMode.Survival)
                currentState = AIState.Roam;
            return;
        }

        if (distance <= attackDistance)
        {
            currentState = AIState.Attack;
        }
    }

    void attack(Player PlayerTarget = null, DefenceObject DefenceTarget = null)
    {
        agent.ResetPath();
        float distance = 0f;
        if (PlayerTarget != null)
            distance = Vector3.Distance(transform.position, PlayerTarget.transform.position);
        else if (DefenceTarget != null)
            distance = Vector3.Distance(transform.position, DefenceTarget.transform.position);

        if (GameManager.gameInstance.GetGameMode() == GameMode.Survival) 
        { 
           
        }


        if (distance > attackDistance)
        {
            if (GameManager.gameInstance.GetGameMode() == GameMode.Defence)
            {
                if(distance > aggroRange)
                {
                    TravelToTarget();
                }
                else                
                {
                    currentState = AIState.Chase;
                } 
                return;
            }
            
            else if (GameManager.gameInstance.GetGameMode() == GameMode.Survival)
                currentState = AIState.Chase;
            return;
        }

        if (data.isRanged && Time.time >= nextAttack)
        {
            if (isAttacking)
                return;


            nextAttack = Time.time + attackCooldown;

            isAttacking = true;

            if (animator != null)
                {
                    animator.SetTrigger("Attack");
                }
                else
                    RangedAttack();
        }
        else
        {
            Debug.Log("Meele Attack");
            if(PlayerTarget != null)
                MeeleAttack(distance, PlayerTarget);
            else if(DefenceTarget != null)
                MeeleAttack(distance, null, DefenceTarget);
        }

        if(PlayerTarget != null)
            transform.LookAt(PlayerTarget.transform);
        else if(DefenceTarget != null)
            transform.LookAt(DefenceTarget.transform);

    }

    public void AttackFinished()
    {
        isAttacking = false;
    }

    [ContextMenu("Defence Mode Actions")]

    void TravelToTarget()
    {
        float playerDistance = Vector3.Distance(transform.position, target.transform.position);
        float targetDistance = Vector3.Distance(transform.position, DTarget.transform.position);
        if (DTarget == null)
        {
            Debug.LogWarning("No Defence Target found!");
            return;
        }
         if(playerDistance <= aggroRange)
         {
           chase();
         }
         if(targetDistance <= attackDistance)
         {
            attack(null, DTarget);
        }
        else
            agent.SetDestination(DTarget.transform.position);
    }


    public void MeeleAttack(float distance, Player PlayerTarget = null, DefenceObject DefenceTarget = null)
    {
        Idamage TargetDamageable = null;
        if(PlayerTarget != null)
            TargetDamageable = PlayerTarget.GetComponent<Idamage>();
        else if(DefenceTarget != null)
            TargetDamageable = DefenceTarget.GetComponent<Idamage>();

        if (Time.time >= nextAttack)
        {
           if (isAttacking)
                return;

            nextAttack = Time.time + attackCooldown;
                        isAttacking = true;
            if (( animator != null))
            {
                animator.SetTrigger("Attack");
                if(DefenceTarget != null)
                {
                    Debug.Log("Hit Defence Object!");
                    TargetDamageable.takeDamage(data.damage);
                }
            }
            else if (distance < attackDistance)
            {
                Debug.Log("Hit Player!");

                TargetDamageable.takeDamage(data.damage);
            }
            else
                return;
        }
    }

   

    public void RangedAttack()
    {
        float playerDistance = Vector3.Distance(transform.position, target.transform.position);
        float targetDistance = 0;
        if (DTarget != null)
        {
             targetDistance = Vector3.Distance(transform.position, DTarget.transform.position);
        }
      

        if (Time.time >= nextAttack)
        {
            nextAttack = Time.time + attackCooldown;

            Debug.Log("Ranged Attack");

            Vector3 spawnPosition;
            Quaternion spawnRotation;

            if (AttackLocations.Length == 0)
            {
                spawnPosition = transform.position + transform.forward;
                spawnRotation = transform.rotation;
            }
            else
            {
                int randomIndex = Random.Range(0, AttackLocations.Length);

                spawnPosition = AttackLocations[randomIndex].position;
                spawnRotation = AttackLocations[randomIndex].rotation;
            }

            if (playerDistance <= attackDistance)
            {
                transform.LookAt(target.transform); 
                Instantiate(
                data.projectilePrefab,
                spawnPosition,
                spawnRotation
            ).Initialize(
                target.transform,   // Pass the target itself for soft tracking
                data.damage
            );
            }
            else if (targetDistance <= attackDistance && playerDistance > attackDistance)
            {
                transform.LookAt(DTarget.transform);
                Instantiate(
                data.projectilePrefab,
                spawnPosition,
                spawnRotation
            ).Initialize(
                DTarget.transform,   // Pass the target itself for soft tracking
                data.damage
            );
            }
        }
    }


    void alert()
    {




    }

    void LookForPlayer()
    {
        canSeePlayer = false;

        float distance = Vector3.Distance(transform.position, target.transform.position);

        if (distance > visionDistance)
            return;

        Vector3 direction = (target.transform.position - eyes.position).normalized;

        if (Physics.Raycast(eyes.position, direction, out RaycastHit hit, visionDistance))
        {
            Debug.Log("Hit: " + hit.collider.name);
            
            if (hit.collider.CompareTag("Obstacle"))
            {
                Debug.DrawRay(eyes.position, direction * hit.distance, Color.yellow);
                canSeePlayer = false;
                return;
            }
            if (hit.collider.CompareTag("Enemy"))
            {
                Debug.DrawRay(eyes.position, direction * hit.distance, Color.white);
                return;
            }
            if (hit.collider.CompareTag("Player"))
            {
                Debug.DrawRay(eyes.position, direction * hit.distance, Color.red);
                canSeePlayer = true;
            }
        }
    }

    void CivilianBehavior()
    {
        Roam();
    }
}
