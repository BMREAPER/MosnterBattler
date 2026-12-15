using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerKinimatics : MonoBehaviour
{

    [SerializeField] Transform aimTarget;
    [SerializeField] float aimDistance = 100f;

    [Header("IK Components")]
    [SerializeField] private RigBuilder rigBuilder;
    [SerializeField] private Rig rig;
    [SerializeField] TwoBoneIKConstraint rightHandIK;
    [SerializeField] TwoBoneIKConstraint leftHandIK;
    [SerializeField] private Transform rightHandIKTarget;
    [SerializeField] private Transform leftHandIKTarget;
    [SerializeField] private MultiAimConstraint bodyConstraint;
    private Transform currentRightGrip;
    private Transform currentLeftGrip;
    Player player;
    bool skipAdjustment = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //rigDebug();
    }

    void rigDebug()
    {
        Debug.Log("=== IK DEBUG ===");

        Debug.Log("Animator: " + GetComponent<Animator>());
        Debug.Log("Rig Builder: " + rigBuilder);
        Debug.Log("Rig Weight: " + (rig != null ? rig.weight : -1));

        Debug.Log("Rig Builder Is Active: " + rigBuilder.enabled);

        Debug.Log("Build Result: " + rigBuilder.Build());

        Debug.Log("Rig Layers: " + rigBuilder.layers.Count);

        if (rigBuilder != null)
        {
            Debug.Log("Rig Builder Enabled: " + rigBuilder.enabled);
            Debug.Log("Rig Layers: " + rigBuilder.layers.Count);
        }

        if (rightHandIK != null)
        {
            Debug.Log("Constraint Weight: " + rightHandIK.weight);
            Debug.Log("Root: " + rightHandIK.data.root);
            Debug.Log("Mid: " + rightHandIK.data.mid);
            Debug.Log("Tip: " + rightHandIK.data.tip);
            Debug.Log("Target: " + rightHandIK.data.target);
            Debug.Log("Hint: " + rightHandIK.data.hint);
        }
        //Debug.Log("Animator Avatar: " + player.GetAnimator().avatar.name);
        Debug.Log("Animator Root: " + player.GetAnimator().transform.root.name);

        Debug.Log(
            "Right Arm belongs to Animator hierarchy: " +
            rightHandIK.data.root.IsChildOf(player.GetAnimator().transform)
        );

        Debug.Log("Graph Valid: " + rigBuilder.graph.IsValid());

        Debug.Log("Rig Layer Active: " + rigBuilder.layers[0].active);

        Debug.Log("Rig Layer Weight: " + rigBuilder.layers[0].rig.weight);

        Debug.Log("Animator Enabled: " + player.GetAnimator().enabled);

        //Debug.Log("Animator Is Initialized: " + player.GetAnimator().isInitialized);

        Debug.Log("Right IK Weight: " + rightHandIK.weight);

        StartCoroutine(CheckRigAfterInitialization());
    }

    IEnumerator CheckRigAfterInitialization()
    {
        yield return null;

        Debug.Log("=== SECOND IK CHECK ===");

        //Debug.Log("Animator Initialized: " + player.GetAnimator().isInitialized);
        Debug.Log("Graph Valid: " + rigBuilder.graph.IsValid());

        Debug.Log("Right Hand Position: " +
            rightHandIK.data.tip.position);

        Debug.Log("Target Position: " +
            rightHandIK.data.target.position);
    }

    // Update is called once per frame
    void Update()
    {
      
    }
    
    public void AdjustHands()
    {
        if (player.GetPlayerWeapons().GetWeapon() == null)
        {if(skipAdjustment) return;
            Debug.LogWarning("No weapon equipped. Disabling IK.");
            DisableWeaponIK();
            skipAdjustment = true;
            return;
        }
        else
        {
            skipAdjustment = false;
            currentLeftGrip = player.GetPlayerWeapons().GetWeaponModel().GetComponent<WeaponHolder>().leftHandGrip;
            currentRightGrip = player.GetPlayerWeapons().GetWeaponModel().GetComponent<WeaponHolder>().rightHandGrip;

            if (currentRightGrip != null && rightHandIKTarget != null)
            {
                rightHandIK.weight = 1f;
                rightHandIKTarget.SetPositionAndRotation(
                    currentRightGrip.position,
                    currentRightGrip.rotation
                );
               // Debug.Log("Right Hand IK Target Position: " + rightHandIKTarget.position);
            }
           

            if (currentLeftGrip != null && leftHandIKTarget != null)
            {
                leftHandIK.weight = 1f;
                leftHandIKTarget.SetPositionAndRotation(
                    currentLeftGrip.position,
                    currentLeftGrip.rotation
                );
               // Debug.Log("Left Hand IK Target Position: " + leftHandIKTarget.position);
            }
           
        }
    }

    public void adjustWeaponIK(GameObject currentWeaponModel)
    {
        if (currentWeaponModel == null) return;

        WeaponHolder grip = currentWeaponModel.GetComponent<WeaponHolder>();
        if (grip == null)
        {
            Debug.LogError("WeaponHolder missing on " + currentWeaponModel.name);
            DisableWeaponIK();
            return;
        }

        // Cache the weapon's grip transforms for LateUpdate to follow
        currentRightGrip = grip.rightHandGrip;
        currentLeftGrip = grip.leftHandGrip;

        // Enable IK weights (only enable left hand if the weapon actually has a left grip)
        rightHandIK.weight = (currentRightGrip != null) ? 1f : 0f;
        leftHandIK.weight = (currentLeftGrip != null) ? 1f : 0f;
    }

    void DisableWeaponIK()
    {
        currentRightGrip = null;
        currentLeftGrip = null;
        rightHandIK.weight = 0f;
        leftHandIK.weight = 0f;
    }

    public void SetRightHandIKTarget(Transform rightGrip)
    {
        currentRightGrip = rightGrip;
    }

    public void SetLeftHandIKTarget(Transform leftGrip)
    {
        currentLeftGrip = leftGrip;
    }

    public void UpdateBodyAimr()
    {
        if (bodyConstraint == null || aimTarget == null)
            return;

        Ray ray = player.GetPlayerCamera().ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        Vector3 targetPosition;

        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance))
        {
            targetPosition = hit.point;
        }
        else
        {
            targetPosition = ray.origin + ray.direction * aimDistance;
        }

        aimTarget.position = targetPosition;
    }

    public void SetPlayer(Player Player)
    {
        player = Player;
    }

    
}
