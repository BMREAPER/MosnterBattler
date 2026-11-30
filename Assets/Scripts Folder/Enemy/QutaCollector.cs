using System.Collections;
using UnityEngine;

public class QutaCollector : MonoBehaviour, InteractInterface
{
    float Quota = 5; // The quota of items to collect
    float QuotaTimmer = 10f; // The time limit to collect the quota
    float QuotaScale = 1; // The scale of the quota (e.g., 1 for normal, 2 for double, etc.)
    float timesCompleted;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartTimer();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Interact(Player player)
    {
        // Implement the interaction logic here
        Debug.Log("Interacted with QutaCollector");

        if(GameManager.gameInstance.GetScore() >= Quota)
        {
            GameManager.gameInstance.AddScore((int)-Quota);
            timesCompleted++;
            increaseQuota();
            Debug.Log("Quota completed! New quota: " + Quota);
            ResetTimer();
        }
        else
        {
            GameManager.gameInstance.SendMessage("You're Killing me boy");
            //Debug.Log("Not enough score to complete the quota. Current score: " + GameManager.gameInstance.GetScore());
        }

    }

    public void Interact2(Player player)
    {
        //give up
        GameManager.gameInstance.LoseState();
       
    }

    void increaseQuota()
    {
        Quota += (QuotaScale * Mathf.Pow(timesCompleted, 2));
     
    }

    void StartTimer()
    {
        StartCoroutine(QuotaTimer());
    }

    void ResetTimer()
    {
        StopCoroutine(QuotaTimer());
        StartCoroutine(QuotaTimer());
    }

    IEnumerator QuotaTimer()
    {
        float timer = QuotaTimmer;
        while (timer > 0)
        {
            yield return new WaitForSeconds(1f);
            timer--;
        }
        // Time's up, handle the quota failure
        GameManager.gameInstance.SendMessage("Time's up! You failed to complete the quota.");
    }
}
