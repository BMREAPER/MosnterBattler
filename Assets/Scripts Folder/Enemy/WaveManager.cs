using UnityEngine;
using UnityEngine.AI;

public class WaveManager : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    [SerializeField] EnemyAI[] meleeEnemies;
    [SerializeField] int meleeEnemyCount;
    [SerializeField] EnemyAI[] rangedEnemies;
    [SerializeField] int rangedEnemyCount;
    [SerializeField] EnemyAI[] bossEnemies;
    [SerializeField] int bossEnemyCount;


    [Header("Spawn Settings")]
    [SerializeField] Transform player;
    [SerializeField] float minimumSpawnDistance = 10f;
    [SerializeField] float maximumSpawnDistance = 30f;
    [SerializeField] int maxSpawnAttempts = 30;
    [SerializeField] float spawnAreaHeight = 0f;
    [SerializeField] Transform spawnLocations;

    int enemyCount;
    int roundCount = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        FindEnemies();
        if (enemyCount <= 0)
        {
            SpawnEnemies();
            roundCount++;
            GameManager.gameInstance.DisplayMessage("Round " + roundCount, 2f);
            GameManager.gameInstance.AddScore(100 * (roundCount/2)); // Add score based on the round number
            GameManager.gameInstance.SetRoundCount(roundCount);
        }
    }

    void FindEnemies()
    {
       enemyCount = FindObjectsOfType<EnemyAI>().Length;
    }


    void SpawnEnemies()
    {
        // Spawn melee enemies
        if (meleeEnemies.Length > 0) { 
        for (int i = 0; i < meleeEnemyCount + roundCount; i++)
        {
                if (spawnLocations != null && spawnLocations.childCount > 0)
                {
                    int randomIndex = Random.Range(0, spawnLocations.childCount);
                    Transform spawnPoint = spawnLocations.GetChild(randomIndex);
                    Instantiate(meleeEnemies[randomIndex], spawnPoint.position, Quaternion.identity);
                }
                else
                {
                    int randomIndex = Random.Range(0, meleeEnemies.Length);
                    Instantiate(meleeEnemies[randomIndex], GetRandomSpawnPosition(), Quaternion.identity);
                }
        }
    }
        // Spawn ranged enemies
        if (rangedEnemies.Length > 0)
        {
                if (spawnLocations != null && spawnLocations.childCount > 0)
                {
                    for (int i = 0; i < rangedEnemyCount + roundCount; i++)
                    {
                        int randomIndex = Random.Range(0, spawnLocations.childCount);
                        Transform spawnPoint = spawnLocations.GetChild(randomIndex);
                        Instantiate(rangedEnemies[randomIndex], spawnPoint.position, Quaternion.identity);
                    }
                }
                else
                {
                    for (int i = 0; i < rangedEnemyCount + roundCount; i++)
                    {
                        int randomIndex = Random.Range(0, rangedEnemies.Length);
                        Instantiate(rangedEnemies[randomIndex], GetRandomSpawnPosition(), Quaternion.identity);
                    }
                }
        }
        // Spawn boss enemies
        if (bossEnemies.Length > 0)
        {
            if (spawnLocations != null && spawnLocations.childCount > 0)
            {
                for (int i = 0; i < bossEnemyCount; i++)
                {
                    int randomIndex = Random.Range(0, spawnLocations.childCount);
                    Transform spawnPoint = spawnLocations.GetChild(randomIndex);
                    Instantiate(bossEnemies[randomIndex], spawnPoint.position, Quaternion.identity);
                }
            }
            else
            {
                for (int i = 0; i < bossEnemyCount; i++)
                {
                    int randomIndex = Random.Range(0, bossEnemies.Length);
                    Instantiate(bossEnemies[randomIndex], GetRandomSpawnPosition(), Quaternion.identity);
                }
            }
        }
    }

    Vector3 GetRandomSpawnPosition()
    {
        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            // Pick a random direction
            Vector2 randomCircle = Random.insideUnitCircle.normalized;

            // Pick a random distance
            float distance = Random.Range(
                minimumSpawnDistance,
                maximumSpawnDistance
            );

            // Position relative to player
            Vector3 randomPosition = player.position + new Vector3(
                randomCircle.x * distance,
                0f,
                randomCircle.y * distance
            );

            // Find the closest point on the NavMesh
            if (NavMesh.SamplePosition(
                randomPosition,
                out NavMeshHit hit,
                5f,
                NavMesh.AllAreas))
            {
                // Make absolutely sure the NavMesh position
                // is still far enough from the player
                if (Vector3.Distance(player.position, hit.position) >= minimumSpawnDistance)
                {
                    return hit.position;
                }
            }
        }

        // If no valid location was found after all attempts,
        // return a position in front of the player as a fallback.
        return player.position + player.forward * minimumSpawnDistance;
    }
}