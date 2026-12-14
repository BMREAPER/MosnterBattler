
using Unity.Netcode;
using UnityEngine;

public class Projectile : NetworkBehaviour
{
    private Vector3 direction;
    private float damage;

    // Soft tracking variables
    private Transform trackingTarget;
    private bool isTracking = false;
    private float trackingTimer;

    [SerializeField] private float speed = 20f;
    [SerializeField] private float trackingDuration = 0.3f;
    [SerializeField] private float trackingStrength = 5f;

    public bool PlayerProjectile = false;

    // Used by player (UNCHANGED)
    public void Initialize(Vector3 dir, float dmg)
    {
        direction = dir.normalized;
        damage = dmg;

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

        Destroy(gameObject, 5f);
    }


    private void OnTriggerEnter(Collider other)
    {
        // Ignore non-solid trigger zones (e.g., checkpoints, pickups)
        if (other.isTrigger) return;

        // Check parent objects as well in case hitboxes are on child objects
        if (other.GetComponentInParent<Idamage>() is Idamage target)
        {
            // Friendly fire checks
            if (PlayerProjectile && other.CompareTag("Player")) return;
            else if (!PlayerProjectile && other.CompareTag("Enemy")) return;
            else
                target.takeDamage(damage);
        }

        // Destroy projectile on impact with any solid object or target
        Destroy(gameObject);
    }
}