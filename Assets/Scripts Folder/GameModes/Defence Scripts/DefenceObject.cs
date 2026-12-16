using UnityEngine;
using UnityEngine.AI;

public class DefenceObject : MonoBehaviour, Idamage
{
    public float HitPoints;
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform target;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       GameManager.gameInstance.SetGameMode(GameMode.Defence);
    }

    // Update is called once per frame
    void Update()
    {
        
    }


   public  void takeDamage(float amountOfDamageTaken, ulong attackerClientId)
    {
        HitPoints -= amountOfDamageTaken;
    }

   public  float GetHealth()
    {
        return HitPoints;
    }

   public  void CutSpeed(float duration, float strength)
    {

    }

    public void TickDamage(float duration, float amountpertick, float tickrate)
    {

    }


}
