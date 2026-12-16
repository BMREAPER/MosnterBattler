
using Unity.Netcode;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    private Vector3 direction;
    private float damage;
    private ulong attackerClientId;

    // Soft tracking variables
    private Transform trackingTarget;
    private bool isTracking = false;
    private float trackingTimer;

    private float lifetime = 5f;
    private float timer;

    [SerializeField] private float speed = 20f;
    [SerializeField] private float trackingDuration = 0.3f;
    [SerializeField] private float trackingStrength = 5f;

    public bool PlayerProjectile = false;

    // Used by player (UNCHANGED)




    public void Initialize(Vector3 dir, float dmg, ulong attackerId)
    {
        direction = dir.normalized;
        damage = dmg;
        attackerClientId = attackerId;
        isTracking = false;
    }


    // Used by enemy
    public void Initialize(Transform target, float dmg)
    {
        trackingTarget = target;
        damage = dmg;
  

        direction = (target.position - transform.position).normalized;

        isTracking = true;
        trackingTimer = 0f;
    }


    void Update()
    {
        if (!IsServer) return;

        timer += Time.deltaTime;

        if (timer >= lifetime)
        {
            NetworkObject.Despawn(true);
            return;
        }

        // Soft tracking phase
        if (isTracking && trackingTarget != null)
        {
            if (trackingTimer < trackingDuration)
            {
                trackingTimer += Time.deltaTime;

                Vector3 targetDirection =
                    (trackingTarget.position - transform.position).normalized;


                direction = Vector3.Lerp(
                    direction,
                    targetDirection,
                    trackingStrength * Time.deltaTime
                );
            }
            else
            {
                // Stop tracking
                isTracking = false;
            }
        }


        transform.position += direction * speed * Time.deltaTime;

        transform.forward = direction;

    }


    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer || !IsSpawned)
            return;

        Idamage target = other.GetComponentInParent<Idamage>();

        if (target != null)
        {
            // Friendly fire checks.
            if (PlayerProjectile && other.CompareTag("Player"))
                return;

            if (!PlayerProjectile && other.CompareTag("Enemy"))
                return;

            target.takeDamage(damage, attackerClientId);

            NetworkObject.Despawn(true);
            return;
        }

        // Ignore unrelated trigger zones.
        if (other.isTrigger)
            return;

        // Destroy on solid environmental collision.
        NetworkObject.Despawn(true);
    }
}