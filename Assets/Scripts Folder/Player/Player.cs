using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{



  

   

    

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
    [SerializeField] PlayerKinimatics playerKinimaticsControler;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovementControler.SetAnimator(animator);
        playerWeaponsControler.SetAnimator(this);
        playerWeaponsControler.setPlayer(this);
        playerKinimaticsControler.SetPlayer(this);


        OrginalCamera = playerCamera;
        interactable.intitialize(this, playerCamera.transform);
        //TestRightHandIK();
     
    }

   



    // Update is called once per frame
    void Update()
    {

        playerMovementControler.Move();
        playerWeaponsControler.Weapon();
        playerKinimaticsControler.UpdateBodyAimr();
        UpdateAmmoUI();
        UpdateScore();
     
        updateCrosshair();

    }

    void LateUpdate()
    {
       
    }

   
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
    public PlayerKinimatics GetPlayerKinimatics()
    {
        return playerKinimaticsControler;
    }
}
