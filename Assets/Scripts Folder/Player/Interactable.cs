using UnityEngine;
using UnityEngine.InputSystem;

public class Interactable : MonoBehaviour
{
    public Transform cameraPos;
    public int aimDistance = 10;

    [Tooltip("Exclude the Player layer so the ray doesn't hit your own body.")]
    public LayerMask lineOfSightMask = ~0;

    Player Player;

    // Track focused target and highlight data
    private GameObject currentTarget;
    private Renderer targetRenderer;
    private Color originalColor;

    public void intitialize(Player player, Transform CameraPos)
    {
        cameraPos = CameraPos;
        Player = player;
    }

    void Update()
    {
        ShootRay();
    }

    void ShootRay()
    {
        Ray ray = new Ray(cameraPos.position, cameraPos.forward);
        Debug.DrawRay(ray.origin, ray.direction * aimDistance, Color.red);

        // Raycast out into the world
        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, lineOfSightMask, QueryTriggerInteraction.Collide))
        {
            // Directly check if the hit object or its parent implements InteractInterface
            var interactable = hit.collider.GetComponentInParent<InteractInterface>();

            if (interactable != null)
            {
                // Get the main GameObject that holds the script
                GameObject hitObject = (interactable as MonoBehaviour).gameObject;

                // Update target ONLY when aiming at a NEW interactable
                if (currentTarget != hitObject)
                {
                    ClearTarget();
                    currentTarget = hitObject;

                    HighlightTarget(currentTarget);
                    UpdateDisplayUI(hit.collider);
                }

                // Handle Input
                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    interactable.Interact(Player);
                }
                if (Keyboard.current.cKey.wasPressedThisFrame)
                {
                    interactable.Interact2(Player);
                }

                return; // Exit early while looking at an interactable
            }
        }

        // Clear target state when looking away or at non-interactables
        if (currentTarget != null)
        {
            ClearTarget();
        }
    }

    void HighlightTarget(GameObject target)
    {
        if (target.TryGetComponent<Renderer>(out targetRenderer) || (targetRenderer = target.GetComponentInChildren<Renderer>()) != null)
        {
            originalColor = targetRenderer.material.color;
            targetRenderer.material.color = new Color(1f, 1f, 0f, 0.5f);
        }
    }

    void ClearTarget()
    {
        if (currentTarget == null) return;

        if (targetRenderer != null)
        {
            targetRenderer.material.color = originalColor;
            targetRenderer = null;
        }

        currentTarget = null;
    }

    void UpdateDisplayUI(Collider hitCollider)
    {
        if (hitCollider.GetComponentInParent<Pickup>() is Pickup pickup && pickup.weapon != null)
        {
            GameManager.gameInstance.DisplayMessage($"Press E to pick up {pickup.weapon.name} for {pickup.cost} score.");
        }
        else if (hitCollider.GetComponentInParent<Door>() is Door door)
        {
            GameManager.gameInstance.DisplayMessage($"Press E to open {door.name} for {door.cost} score.");
        }
        else if(hitCollider.GetComponentInParent<AmmoBox>() is AmmoBox ammoBox)
        {
            GameManager.gameInstance.DisplayMessage($"Press E to buy ammo for {ammoBox.GetCost(Player)} score.  Press C to buy max ammo for {ammoBox.MaxAmmoCost} score.");
        }
        else
        {
            GameManager.gameInstance.DisplayMessage($"Press E to interact with {hitCollider.name}");
        }
    }
}