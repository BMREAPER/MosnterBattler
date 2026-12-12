using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("IK Components")]
    [SerializeField] private RigBuilder rigBuilder;
    [SerializeField] private Rig rig;
    [SerializeField] TwoBoneIKConstraint rightHandIK;
    [SerializeField] TwoBoneIKConstraint leftHandIK;
    [SerializeField] private Transform rightHandIKTarget;
    [SerializeField] private Transform leftHandIKTarget;
    private Transform currentRightGrip;
    private Transform currentLeftGrip;
    [SerializeField] private MultiAimConstraint bodyConstraint;


  

   

    

    [Header("Animation")]
    [SerializeField] Animator animator;
  
    [Header("Audio")]
    [SerializeField] AudioSource audioSource;
    [SerializeField] AudioClip aTakeDamage;

    [SerializeField] Camera playerCamera;
    [SerializeField] CameraController cameraController;
    private Camera OrginalCamera;

    [Header("Aiming")]
    [SerializeField] Transform aimTarget;
    [SerializeField] float aimDistance = 100f;
    [SerializeField] LayerMask aimAimableLayers;

    [SerializeField] Transform playerModel;
    [SerializeField] float aimRotationSpeed = 10f;
    [SerializeField] UnityEngine.UI.Image crosshair;
 

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI ammoInWeapon;
    [SerializeField] private TextMeshProUGUI totalAmmo;
    [SerializeField] private TextMeshProUGUI Divider;
    [SerializeField] private TextMeshProUGUI Score;

    [Header("Interact")]
    [SerializeField] Interactable interactable;

    private float currentHealth;


   

    [SerializeField] private Transform testTarget;

    [SerializeField] PlayerMovement playerMovementControler;
    [SerializeField] PlayerHealth playerHealthControler;
    [SerializeField] PlayerWeapons playerWeaponsControler;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovementControler.SetAnimator(animator);
        playerWeaponsControler.SetAnimator(this);
        playerWeaponsControler.setPlayer(this);



        OrginalCamera = playerCamera;
        interactable.intitialize(this, playerCamera.transform);
        //TestRightHandIK();
      
        rigDebug();
    }

    void TestRightHandIK()
    {
        if (testTarget == null)
        {
            Debug.LogError("Test Target has not been assigned!");
            return;
        }

        var data = rightHandIK.data;

        data.target = testTarget;
        rightHandIK.data = data;

        rightHandIK.weight = 1f;

        Debug.Log("Test target assigned: " + rightHandIK.data.target);

        for (int i = 0; i < rigBuilder.layers.Count; i++)
        {
            var layer = rigBuilder.layers[i];

            Debug.Log(
                $"Layer {i}: " +
                $"Rig = {layer.rig}, " +
                $"Active = {layer.active}"
            );
        }

        Debug.Log("Avatar Assigned: " + (animator.avatar != null));

        if (animator.avatar != null)
        {
            Debug.Log("Avatar Valid: " + animator.avatar.isValid);
            Debug.Log("Avatar Human: " + animator.avatar.isHuman);
        }

        Debug.Log("Animator Enabled: " + animator.enabled);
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
        Debug.Log("Animator Avatar: " + animator.avatar.name);
        Debug.Log("Animator Root: " + animator.transform.root.name);

        Debug.Log(
            "Right Arm belongs to Animator hierarchy: " +
            rightHandIK.data.root.IsChildOf(animator.transform)
        );

        Debug.Log("Graph Valid: " + rigBuilder.graph.IsValid());

        Debug.Log("Rig Layer Active: " + rigBuilder.layers[0].active);

        Debug.Log("Rig Layer Weight: " + rigBuilder.layers[0].rig.weight);

        Debug.Log("Animator Enabled: " + animator.enabled);

        Debug.Log("Animator Is Initialized: " + animator.isInitialized);

        Debug.Log("Right IK Weight: " + rightHandIK.weight);

        StartCoroutine(CheckRigAfterInitialization());
    }

    IEnumerator CheckRigAfterInitialization()
    {
        yield return null;

        Debug.Log("=== SECOND IK CHECK ===");

        Debug.Log("Animator Initialized: " + animator.isInitialized);
        Debug.Log("Graph Valid: " + rigBuilder.graph.IsValid());

        Debug.Log("Right Hand Position: " +
            rightHandIK.data.tip.position);

        Debug.Log("Target Position: " +
            rightHandIK.data.target.position);
    }
    // Update is called once per frame
    void Update()
    {

        playerMovementControler.Move();
        playerWeaponsControler.Weapon();
        UpdateAmmoUI();
        UpdateScore();
        //UpdateAim();
        //UpdateBodyAim();
        updateCrosshair();
        UpdateBodyAimr();
      

     
       
       /* if(equipedWeapon == null)
        {
            DisableWeaponIK();
        }*/

    }

    void LateUpdate()
    {
 /*       if (equipedWeapon == null) return;

        if (currentRightGrip != null && rightHandIKTarget != null)
        {
            rightHandIKTarget.SetPositionAndRotation(
                currentRightGrip.position,
                currentRightGrip.rotation
            );
        }

        if (currentLeftGrip != null && leftHandIKTarget != null)
        {
            leftHandIKTarget.SetPositionAndRotation(
                currentLeftGrip.position,
                currentLeftGrip.rotation
            );
        }*/
    }

    //Weapon Use


    


    //Weapon Code

    // Switch between primary and secondary weapons
   
/*    void AimDownSights()
    {
        WeaponHolder sights = currentWeaponModel.GetComponent<WeaponHolder>();

        if (sights != null && sights.weaponCamera != null && canADS == true)
        {
            StartCoroutine(CanADS());
            if (toggleAim == false)
            {
                sights.weaponCamera.gameObject.SetActive(true);
                playerCamera = sights.weaponCamera;
                cameraController.SetCamera(sights.weaponCamera);
                toggleAim = true;
            }
            else
            {
                sights.weaponCamera.gameObject.SetActive(false);
                playerCamera = OrginalCamera;
                cameraController.SetCamera(OrginalCamera);
                toggleAim = false;
            }
        }
        else
        {
            Debug.LogWarning("WeaponHolder or weaponCamera is missing on " + currentWeaponModel.name);
            return;
        }

    }

    IEnumerator CanADS()
    {
        canADS = false;
        yield return new WaitForSeconds(0.1f);
        canADS = true;
    }
*/
    void updateCrosshair()
    {
        if (crosshair != null)
        {
            Ray ray = new Ray(
           playerCamera.transform.position,
           playerCamera.transform.forward
             );

            if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, ~aimAimableLayers))
            {
                if (hit.collider.CompareTag("Enemy"))
                {
                    crosshair.color = Color.red;

                }
                else
                {
                    crosshair.color = Color.white;
                }
            }
            else
            {
                crosshair.color = Color.white;
            }

        }
   

    }

    void UpdateBodyAimr()
    {
        if (bodyConstraint == null || aimTarget == null)
            return;

        Ray ray = playerCamera.ViewportPointToRay(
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

    void UpdateAmmoUI()
    {
        if (playerWeaponsControler.GetWeapon() == null || playerWeaponsControler.GetWeapon().ammoType == AmmoType.None)
        {
            // Hide UI elements
            ammoInWeapon.gameObject.SetActive(false);
            totalAmmo.gameObject.SetActive(false);
            Divider.gameObject.SetActive(false);
        }
        else
        {
            // Show UI elements
            ammoInWeapon.gameObject.SetActive(true);
            totalAmmo.gameObject.SetActive(true);
            Divider.gameObject.SetActive(true);
            if (ammoInWeapon != null)
            {
                ammoInWeapon.text = playerWeaponsControler.GetWeapon() != null ? playerWeaponsControler.GetWeapon().currentAmmo.ToString() : "0";
            }
            if (totalAmmo != null)
            {
                totalAmmo.text = playerWeaponsControler.GetAmmoType().ToString();
            }
        }
    }

    /*   void UseAbility()
       {
           if(abilityWeapon != null)
           {
              if (abilityWeapon.weaponType == WeaponType.Ranged)
              {
                   // Implement ranged ability logic
                   GameObject projectile = Instantiate(abilityWeapon.projectilePrefab, transform.position + transform.forward, Quaternion.identity);
               }
              else if (abilityWeapon.weaponType == WeaponType.Melee)
              {
                   // Implement melee ability logic

              }
           }
       }*/

    void UpdateAim()
    {
        if (playerCamera == null || aimTarget == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, ~aimAimableLayers))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.origin + ray.direction * aimDistance;
        }

        aimTarget.position = targetPoint;
    }

    void UpdateBodyAim()
    {
        Vector3 aimDirection = playerCamera.transform.forward;

        Quaternion targetRotation = Quaternion.LookRotation(aimDirection);

        playerModel.rotation = Quaternion.Slerp(
            playerModel.rotation,
            targetRotation,
            aimRotationSpeed * Time.deltaTime
        );
    }

    //Misc UI Code
    void UpdateScore()
    {
        if (Score != null)
        {
            Score.text = GameManager.gameInstance.GetScore().ToString();
        }
    }

    public Animator GetAnimator()
    {
        return animator;
    }


    // Player Getters
    public PlayerHealth GetPlayerHealth()
    {
        return playerHealthControler;
    }
    public PlayerWeapons GetPlayerWeapons()
    {
        return playerWeaponsControler;
    }
    public PlayerMovement GetPlayerMovement()
    {
        return playerMovementControler;
    }
    public Camera GetPlayerCamera()
    {
        return playerCamera;
    }
    public CameraController GetCameraControler()
    {
        return cameraController;
    }
}
