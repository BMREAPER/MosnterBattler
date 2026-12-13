using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;

public class AIMovement : MonoBehaviour
{
    EnemyAI npc;
    Animator animator;
    [SerializeField] NavMeshAgent agent;
   
    bool canSeePlayer = false;
    public bool alwaysSeesPlayer = false;

    [Header("AI Visual Settings")]
    [SerializeField] float visionDistance = 15f;
    [SerializeField] float attackDistance = 2f;
    [SerializeField] LayerMask obstacleMask;
    [SerializeField] LayerMask playerMask;
    [SerializeField] Transform eyes;

    [Header("AI Movement Settings")]
    [SerializeField] float roamSpeed = 3f;
    [SerializeField] List<Transform> roamPoints;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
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
        if(canSeePlayer == false && npc.data.isCivilian == false) 
            LookForPlayer();
        animator.SetFloat("Speed", agent.velocity.magnitude);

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

    public void Roam()
    {
       if(canSeePlayer == false)
        {
            if (roamPoints.Count == 0)
            {
                Debug.LogWarning("No roam points assigned!");
                return;
            }
            int randomIndex = Random.Range(0, roamPoints.Count);
            Transform randomRoamPoint = roamPoints[randomIndex];
            agent.SetDestination(randomRoamPoint.position);
        }
       else 
        {
            chase();
        }
    }

    public void chase()
    {
        if(npc.GetAICombat().GetTarget() == null)
        {
            Debug.LogWarning("No target found!");
            return;
        }

        if (canSeePlayer)
        {
            agent.SetDestination(npc.GetAICombat().GetTarget().transform.position);

            float distance = Vector3.Distance(transform.position, npc.GetAICombat().GetTarget().transform.position);

            if (distance <= npc.data.attackRange)
            {
                npc.SetAIState(EnemyAI.AIState.Attack);
            }

        }

        else if (!canSeePlayer)
        {
            if (GameManager.gameInstance.GetGameMode() == GameMode.Defence)
            {
                TravelToTarget();
            }

            else
            {
                StartCoroutine(BreakChase());
            }


        }
      
    }

    IEnumerator BreakChase()
    {
        yield return new WaitForSeconds(5f);
        if (canSeePlayer == false)
        {
            npc.SetAIState(EnemyAI.AIState.Roam);
        }
    }
}
