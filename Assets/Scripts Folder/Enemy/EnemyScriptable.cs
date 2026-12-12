using UnityEngine;

[CreateAssetMenu(fileName = "EnemyScriptable", menuName = "Enemy/Enemies")]
public class EnemyScriptable : ScriptableObject
{
    public string enemyName;

    public bool isCivilian;
    public bool isRanged;

    [Header("Stats")]
    public float maxHealth = 100;
    public float damage = 10;
    public float moveSpeed = 5f;
    public float attackRange = 2f;
    public float attackRate = 1f;
    public float aggroRange = 10f;

    public Projectile projectilePrefab;

    [Header("Rewards")]
    public int experienceReward;
    public int goldReward;
    public int points;


    [Header("Visuals")]
    public GameObject enemyPrefab;
    public Material enemyMaterial;

}
