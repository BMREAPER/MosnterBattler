using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class AIICombat : MonoBehaviour
{
    EnemyAI npc;
    [Header("Attack Settings")]
    [SerializeField] Transform[] AttackLocations;
    [SerializeField] PlayerDamageTrigger weapon;

    Player target;
    DefenceObject DTarget;

    private bool isAttacking = false;
    float nextAttack;
    float attackCooldown;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (weapon != null)
        {
            weapon.Initalize(npc.data.damage, 1f / npc.data.attackRate);
        }

        if (GameManager.gameInstance.GetGameMode() == GameMode.Defence)
        {
            DTarget = FindAnyObjectByType<DefenceObject>();

        }

        target = FindObjectOfType<Player>();

    }

    // Update is called once per frame
    void Update()
    {
        attackCooldown = 1f / npc.data.attackRate;
    }
    public void setNPC(EnemyAI npc)
    {
        this.npc = npc;
    }

    void attack(Player PlayerTarget = null, DefenceObject DefenceTarget = null)
    {
        npc.GetAIMovement().GetNavMeshAgent().ResetPath();
        float distance = 0f;
        if (PlayerTarget != null)
            distance = Vector3.Distance(transform.position, PlayerTarget.transform.position);
        else if (DefenceTarget != null)
            distance = Vector3.Distance(transform.position, DefenceTarget.transform.position);

        if (GameManager.gameInstance.GetGameMode() == GameMode.Survival)
        {

        }


        if (distance > npc.data.attackRange)
        {
            if (GameManager.gameInstance.GetGameMode() == GameMode.Defence)
            {
                if (distance > npc.data.aggroRange)
                {
                    //TravelToTarget();
                }
                else
                {
                    npc.SetAIState(EnemyAI.AIState.Chase);
                }
                return;
            }

            else if (GameManager.gameInstance.GetGameMode() == GameMode.Survival)
                npc.SetAIState(EnemyAI.AIState.Chase);
            return;
        }

        if (npc.data.isRanged && Time.time >= nextAttack)
        {
            if (isAttacking)
                return;


            nextAttack = Time.time + attackCooldown;

            isAttacking = true;

            if (npc.GetAnimator() != null)
            {
                npc.GetAnimator().SetTrigger("Attack");
            }
            else
                RangedAttack();
        }
        else
        {
            Debug.Log("Meele Attack");
            if (PlayerTarget != null)
                MeeleAttack(distance, PlayerTarget);
            else if (DefenceTarget != null)
                MeeleAttack(distance, null, DefenceTarget);
        }

        if (PlayerTarget != null)
            transform.LookAt(PlayerTarget.transform);
        else if (DefenceTarget != null)
            transform.LookAt(DefenceTarget.transform);

    }

    public void MeeleAttack(float distance, Player PlayerTarget = null, DefenceObject DefenceTarget = null)
    {
        Idamage TargetDamageable = null;
        if (PlayerTarget != null)
            TargetDamageable = PlayerTarget.GetComponent<Idamage>();
        else if (DefenceTarget != null)
            TargetDamageable = DefenceTarget.GetComponent<Idamage>();

        if (Time.time >= nextAttack)
        {
            if (isAttacking)
                return;

            nextAttack = Time.time + attackCooldown;
            isAttacking = true;
            if ((npc.GetAnimator() != null))
            {
                npc.GetAnimator().SetTrigger("Attack");
                if (DefenceTarget != null)
                {
                    Debug.Log("Hit Defence Object!");
                    TargetDamageable.takeDamage(npc.data.damage);
                }
            }
            else if (distance < npc.data.attackRange)
            {
                Debug.Log("Hit Player!");

                TargetDamageable.takeDamage(npc.data.damage);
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

            if (playerDistance <= npc.data.attackRange)
            {
                transform.LookAt(target.transform);
                Instantiate(
                npc.data.projectilePrefab,
                spawnPosition,
                spawnRotation
            ).Initialize(
                target.transform,   // Pass the target itself for soft tracking
                npc.data.damage
            );
            }
            else if (targetDistance <= npc.data.attackRange && playerDistance > npc.data.attackRange)
            {
                transform.LookAt(DTarget.transform);
                Instantiate(
                npc.data.projectilePrefab,
                spawnPosition,
                spawnRotation
            ).Initialize(
                DTarget.transform,   // Pass the target itself for soft tracking
                npc.data.damage
            );
            }
        }
    }

    public Player GetTarget()
    {
        return target;
    }
    public DefenceObject GetDefenceTarget()
    {
        return DTarget;
    }
}
