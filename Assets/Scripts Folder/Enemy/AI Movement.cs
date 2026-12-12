using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class AIMovement : MonoBehaviour
{
    EnemyAI npc;
    [SerializeField] NavMeshAgent agent;
    bool isCivilian = false;

    bool canSeePlayer = false;
    public bool alwaysSeesPlayer = false;

    [Header("AI Visual Settings")]
    [SerializeField] float visionDistance = 15f;
    [SerializeField] float attackDistance = 2f;
    [SerializeField] LayerMask obstacleMask;
    [SerializeField] LayerMask playerMask;
    [SerializeField] Transform eyes;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GameManager.gameInstance.GetGameMode() == GameMode.Survival)
        {
            if (alwaysSeesPlayer)
            {
                canSeePlayer = true;
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(transform.position, npc.GetAICombat().GetTarget().transform.position);

        LookForPlayer();

    }

    public void setNPC(EnemyAI npc)
    {
        this.npc = npc;
    }

    public NavMeshAgent GetNavMeshAgent()
    {
        return agent;
    }

    void TravelToTarget()
    {
        float playerDistance = Vector3.Distance(transform.position, npc.GetAICombat().GetTarget().transform.position);
        float targetDistance = Vector3.Distance(transform.position, npc.GetAICombat().GetDefenceTarget().transform.position);
        if (npc.GetAICombat().GetDefenceTarget() == null)
        {
            Debug.LogWarning("No Defence Target found!");
            return;
        }
        if (playerDistance <= npc.data.aggroRange)
        {
            chase();
        }
        if (targetDistance <= npc.data.attackRange)
        {
           npc.SetAIState(EnemyAI.AIState.Attack);
        }
        else
            agent.SetDestination(npc.GetAICombat().GetDefenceTarget().transform.position);
    }

    void LookForPlayer()
    {
        canSeePlayer = false;

        float distance = Vector3.Distance(transform.position, npc.GetAICombat().GetTarget().transform.position);

        if (distance > visionDistance)
            return;

        Vector3 direction = (npc.GetAICombat().GetTarget().transform.position - eyes.position).normalized;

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

    void Roam()
    {
        if (canSeePlayer && !isCivilian)
            npc.SetAIState(EnemyAI.AIState.Chase);
    }

    void chase()
    {
        agent.SetDestination(npc.GetAICombat().GetTarget().transform.position);

        float distance = Vector3.Distance(transform.position, npc.GetAICombat().GetTarget().transform.position);

        if (!canSeePlayer)
        {
            if (GameManager.gameInstance.GetGameMode() == GameMode.Defence)
            {
                TravelToTarget();
            }
            else if (GameManager.gameInstance.GetGameMode() == GameMode.Survival)
                npc.SetAIState(EnemyAI.AIState.Roam);
            return;
        }

        if (distance <= npc.data.attackRange)
        {
            npc.SetAIState(EnemyAI.AIState.Attack);
        }
    }
}
