using System.Collections;
using Unity.Netcode;
using UnityEngine;

using static UnityEngine.GraphicsBuffer;

public class EnemyAI : NetworkBehaviour
{
    public enum AIState
    {
        Roam,
        Chase,
        Attack
    }

    public EnemyScriptable data;

  
    [SerializeField] Animator animator;
   
    [Header("AI State")]
    private AIState currentState;
 
    [Header("AI Controlers")]
    [SerializeField] AIMovement AIMovementControler;
    [SerializeField] AIICombat AICombatControler;
    [SerializeField] AiHealth AIHealthControler;

    private void Awake()
    {
        if (data == null)
        {
            Debug.LogError("EnemyScriptable data is not assigned in EnemyAI.");
        }
        AIMovementControler.setNPC(this);
        AICombatControler.setNPC(this);
        AIHealthControler.SetNPC(this);
    }


    void Start()
    {
           

        if (animator != null && data.isRanged == true)
        {
            animator.speed = data.attackRate;
        }

        currentState = AIState.Roam;
    }

    void Update()
    {

     

        if (currentState == AIState.Roam)
        {
            AIMovementControler.Roam(); // Roaming behavior
        }
        else if (currentState == AIState.Chase)
        {
            AIMovementControler.chase(); // Chasing behavior
        }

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

     
         if (currentState == AIState.Attack)
        {
            AICombatControler.attack(); // Attacking behavior
        }


    }
    public AiHealth GetAIHealth()
    {
        return AIHealthControler;
    }

    public void AttackFinished()
    {
        if (GetAICombat())
        GetAICombat().AttackFinished();
        else
            Debug.LogWarning("AICombatControler is null in EnemyAI.AttackFinished()");
    }
}
