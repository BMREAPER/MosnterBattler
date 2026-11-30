using UnityEngine;

public class RandomWeaponSpawner : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WillSpawn();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void SpawnRandomWeapon()
    {
        
        int randomIndex = Random.Range(0, GameManager.gameInstance.WeaponsList.Count);
        GameObject weaponToSpawn = GameManager.gameInstance.WeaponsList[randomIndex];
        Instantiate(weaponToSpawn, transform.position, Quaternion.identity);
    }

    void WillSpawn()
    {
        int randomChance = Random.Range(0, 100);
        if(randomChance < 30) // 30% chance to spawn
        {
            SpawnRandomWeapon();
        }
    }
}
