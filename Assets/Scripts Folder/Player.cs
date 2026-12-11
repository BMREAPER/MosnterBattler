using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, Idamage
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

    [Header("Player Stats")]
    [SerializeField] float maxHealth = 100f;
    [SerializeField] float maxSpeed = 10f;
    [SerializeField] float maxStamina = 100f;
    [SerializeField] float jumpHeight = 2f;
    [SerializeField] float gravity = -9.81f;

    [Header("Jump Settings")]
    [SerializeField] float jumpCooldown = 0.5f;
    public bool hasJumpAnim = false;
    private float jumpTimer = 0f;

    [Header("Player Weapons")]
    [SerializeField] List<Weapon> weapons;
    Weapon equipedWeapon;
    int MagSize = 0;
    int AmmoInMag = 0;
    float attackTimer;
    public int AssultAmmo = 0;
    public int lightAmmo = 0;
    public int ShotgunAmmo = 0;
    public int Arrows = 0;
    public int throwingKnives = 0;

    [Header("Animation")]
    [SerializeField] Animator animator;
    private Vector2 movementInput;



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
    Transform weaponMuzzle;
    public bool toggleAim = false;
    bool canADS = true;

    [SerializeField] Transform weaponHolder;

    GameObject currentWeaponModel;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI ammoInWeapon;
    [SerializeField] private TextMeshProUGUI totalAmmo;
    [SerializeField] private TextMeshProUGUI Divider;
    [SerializeField] private TextMeshProUGUI Score;

    [Header("Interact")]
    [SerializeField] Interactable interactable;

    private float currentHealth;
    private float currentSpeed = 0;
    private float currentStamina;
    private float moveSpeed = 5f;

    [SerializeField] CharacterController controller;
    private Vector3 velocity;

    [SerializeField] private Transform testTarget;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        currentHealth = maxHealth;
        currentStamina = maxStamina;
        moveSpeed = maxSpeed;
        currentSpeed = maxSpeed;
        if (weapons.Count > 0)
        {
            equipedWeapon = weapons[0];
            EquipWeapon(equipedWeapon);
        }
        OrginalCamera = playerCamera;
        interactable.intitialize(this, playerCamera.transform);
        //TestRightHandIK();
        // Get weapon grip component
        WeaponHolder grip = currentWeaponModel.GetComponent<WeaponHolder>();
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
        Move();
        Weapon();
        UpdateAmmoUI();
        UpdateScore();
        //UpdateAim();
        //UpdateBodyAim();
        updateCrosshair();
        UpdateBodyAimr();
        attackTimer -= Time.deltaTime;

        if (jumpTimer > 0f)
        {
            jumpTimer -= Time.deltaTime;
        }
        
       
        if(equipedWeapon == null)
        {
            DisableWeaponIK();
        }

    }


    void LateUpdate()
    {
        if (equipedWeapon == null) return;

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
        }
    }


    void Move()
    {
        moveSpeed = currentSpeed;
        // Get WASD input
        movementInput = Keyboard.current != null
       ? new Vector2(
           (Keyboard.current.dKey.isPressed ? 1 : 0) - (Keyboard.current.aKey.isPressed ? 1 : 0),
           (Keyboard.current.wKey.isPressed ? 1 : 0) - (Keyboard.current.sKey.isPressed ? 1 : 0))
       : Vector2.zero;

        // Convert input into movement direction
        Vector3 move = transform.right * movementInput.x +
                transform.forward * movementInput.y;

        // Normalize so moving diagonally isn't faster
        if (move.magnitude > 1f)
        {
            move.Normalize();
        }

        // Apply horizontal movement
        controller.Move(move * moveSpeed * Time.deltaTime);

        // Keep player grounded
        if (controller.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Jump
        if (Keyboard.current.spaceKey.wasPressedThisFrame && jumpTimer <= 0f)
        {


            if (hasJumpAnim == true)
            {
                animator.SetTrigger("Jump");
            }
            else
                Jump();

            // Start jump cooldown
            jumpTimer = jumpCooldown;
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;

        // Apply vertical movement
        controller.Move(velocity * Time.deltaTime);

        animator.SetFloat("MoveX", movementInput.x, 0.1f, Time.deltaTime);
        animator.SetFloat("MoveY", movementInput.y, 0.1f, Time.deltaTime);
    }

    public void Jump()
    {
        velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
    }

    // Implementing the Idamage interface methods
    public void takeDamage(float amountOfDamageTaken)
    {
        if (currentHealth - amountOfDamageTaken > 0)
        {
            currentHealth -= amountOfDamageTaken;
            AudioManager.audioInstance.PlaySound(playerCamera.transform, aTakeDamage, 1f);
            Debug.Log("Player took damage: " + amountOfDamageTaken + ", Current Health: " + currentHealth);
        }

        else
        {
            currentHealth = 0;
            // Handle player death here (e.g., trigger death animation, reload scene, etc.)
            Debug.Log("Player has died.");
        }
    }

    public float GetHealth()
    {
        return currentHealth;
    }

    public void CutSpeed(float duration, float strength)
    {
        currentSpeed -= strength;
        Invoke(nameof(ResetSpeed), duration);
    }

    public void TickDamage(float duration, float amountPerTick, float tickRate)
    {
        StartCoroutine(ApplyTickDamage(duration, amountPerTick, tickRate));
    }

    private void ResetSpeed()
    {
        currentSpeed = maxSpeed;
    }

    private IEnumerator ApplyTickDamage(float duration, float amountPerTick, float tickRate)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            takeDamage(amountPerTick);
            elapsed += tickRate;
            yield return new WaitForSeconds(tickRate);
        }
    }
    //Weapon Use
    void Weapon()
    {

        if (Keyboard.current != null)
        {
            if (equipedWeapon != null)
            {
                if (equipedWeapon.fireMode == FireMode.Automatic)
                {
                    if (Mouse.current.leftButton.isPressed)
                    {
                        attack();
                    }
                }
                else
                {
                    if (Mouse.current.leftButton.wasPressedThisFrame)
                    {
                        attack();
                    }
                }
            }

            if (Mouse.current.rightButton.isPressed)
            {
                AimDownSights();
            }

            if (Keyboard.current.qKey.wasPressedThisFrame)
            {
                dropWeapon(equipedWeapon);
            }

            if (Keyboard.current.rKey.wasPressedThisFrame)
            {
                StartCoroutine(ReloadTimmer());

            }

            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                switchWeapon();
            }

            if (Keyboard.current.zKey.wasPressedThisFrame)
            {
                UnequipWeapon();
            }

        }

    }

    void SetAnimator(Weapon weapon)
    {

        if (weapon.animationType == WeaponAnimationType.Dagger)
        {
            animator.SetBool("hasDagger", true);
        }
        else
        {
            animator.SetBool("hasDagger", false);
        }

        if (weapon.animationType == WeaponAnimationType.Axe)
        {
            animator.SetBool("hasAxe", true);
        }
        else
        {
            animator.SetBool("hasAxe", false);
        }

        if (weapon.animationType == WeaponAnimationType.Sword)
        {
            animator.SetBool("hasSword", true);
        }
        else
        {
            animator.SetBool("hasSword", false);
        }

        if (weapon.animationType == WeaponAnimationType.Bow)
        {
            animator.SetBool("hasBow", true);
        }
        else
        {
            animator.SetBool("hasBow", false);
        }

        if (weapon.animationType == WeaponAnimationType.throwingKnife)
        {
            animator.SetBool("hasThrowingKnife", true);
        }
        else
        {
            animator.SetBool("hasThrowingKnife", false);
        }

        if (weapon.animationType == WeaponAnimationType.Pistol)
        {
            animator.SetBool("hasPistol", true);
        }
        else
        {
            animator.SetBool("hasPistol", false);
        }

        if (weapon.animationType == WeaponAnimationType.None)
        {
            animator.SetBool("hasDagger", false);
            animator.SetBool("hasAxe", false);
            animator.SetBool("hasSword", false);
            animator.SetBool("hasBow", false);
            animator.SetBool("hasThrowingKnife", false);
            animator.SetBool("isWeaponless", true);
            animator.SetBool("hasPistol", false);
        }


    }


    //Weapon Code

    // Switch between primary and secondary weapons
    void switchWeapon()
    {
        if (weapons.Count > 1)
        {
            int currentIndex = weapons.IndexOf(equipedWeapon);
            int nextIndex = (currentIndex + 1) % weapons.Count;
            equipedWeapon = weapons[nextIndex];
            EquipWeapon(equipedWeapon);
        }

    }



    void EquipWeapon(Weapon weapon)
    {
        equipedWeapon = weapon;

        // Destroy previous weapon
        if (currentWeaponModel != null)
        {
            Destroy(currentWeaponModel);
        }

        // Instantiate weapon
        currentWeaponModel = Instantiate(
            weapon.weaponModel,
            weaponHolder
        );

        // Apply weapon offsets
        currentWeaponModel.transform.localPosition =
            weapon.holdPositionOffset;

        currentWeaponModel.transform.localRotation =
            Quaternion.Euler(weapon.holdRotationOffset);

        currentWeaponModel.transform.localScale = weapon.holdSize;


          // Get muzzle
          weaponMuzzle = currentWeaponModel.transform.Find("Muzzle");

        if (weaponMuzzle == null)
        {
            weaponMuzzle = currentWeaponModel.transform.Find("muzzle");
        }

        if (weaponMuzzle == null)
        {
            Debug.LogWarning(
                "Muzzle transform not found: " + currentWeaponModel.name
            );
        }

        // Set animation
        SetAnimator(weapon);


        adjustWeaponIK();

        // Set ammunition
        MagSize = weapon.magazineSize;
    }

    void EnableWeaponIK()
    {
        WeaponHolder grip =
            currentWeaponModel.GetComponent<WeaponHolder>();

        if (grip == null)
        {
            Debug.LogError("WeaponHolder missing!");
            return;
        }

        rightHandIK.data.target = grip.rightHandGrip;
        leftHandIK.data.target = grip.leftHandGrip;

    }
    void adjustWeaponIK()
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


    void AimDownSights()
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

    public Weapon GetWeapon()
    {
        return equipedWeapon;
    }

    public void addWeapon(Weapon weapon)
    {
        if (weapons.Count < 3)
        {
            weapons.Add(weapon);
            Debug.Log("Weapon added: " + weapon.weaponName);
            if (equipedWeapon == null)
            {
                EquipWeapon(weapon);
            }
        }
        else
        {
            dropWeapon(equipedWeapon);
            weapons.Add(weapon);
            EquipWeapon(weapon);
            Debug.Log("Cannot add more than 2 weapons.");
        }
    }

    void dropWeapon(Weapon weapon)
    {
        if (weapons.Contains(weapon))
        {
            Instantiate(weapon.weaponDrop, transform.position + transform.forward, Quaternion.identity);
            weapons.Remove(weapon);
            if (currentWeaponModel != null)
            {
                Destroy(currentWeaponModel);
                currentWeaponModel = null;
                Debug.Log("Weapon dropped: " + weapon.weaponName);
                if (weapons.Count > 0)
                {
                    switchWeapon();
                }
                else
                {
                    equipedWeapon = null;
                    animator.SetBool("isWeaponless", true);

                }
            }
        }
        else
        {
            Debug.Log("Weapon not found in inventory: " + weapon.weaponName);
        }
    }

    void UnequipWeapon()
    {
        if (currentWeaponModel != null)
        {
            Destroy(currentWeaponModel);
            currentWeaponModel = null;
        }

        animator.SetBool("isWeaponless", true);
    }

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


    void attack()
    {
        if (equipedWeapon == null)
            return;

        if (attackTimer > 0)
            return;

        attackTimer = equipedWeapon.attackRate;

        if (equipedWeapon != null)
        {
            if (equipedWeapon.weaponType == WeaponType.Ranged)
            {
                if (equipedWeapon.animationType != WeaponAnimationType.None && equipedWeapon.hasShootingAnim)
                {
                    animator.SetTrigger("Attack");
                }
                else
                    RangedAttack();
                Debug.Log("Ranged attack executed");
            }
            else if (equipedWeapon.weaponType == WeaponType.Melee)
            {
                // Implement melee attack logic
                if (equipedWeapon.animationType != WeaponAnimationType.None)
                {
                    animator.SetTrigger("Attack");
                    Debug.Log("Melee animation executed");
                }
                else
                {
                    MeleeAttack();
                    Debug.Log("Melee attack executed");
                }
            }
        }
    }

    public void MeleeAttack()
    {
        Collider[] enemies = Physics.OverlapSphere(
            transform.position + transform.forward,
            equipedWeapon.range
        );

        if (equipedWeapon.audio != null)
        {
            AudioManager.audioInstance.PlaySound(playerCamera.transform, equipedWeapon.audio, equipedWeapon.audioVolume);
        }

        foreach (Collider enemy in enemies)
        {
            if (enemy.TryGetComponent<Idamage>(out Idamage damageable))
            {
                damageable.takeDamage(equipedWeapon.damage);
            }
        }
    }


    public void RangedAttack()
    {
        // Validate weapon and muzzle
        if (equipedWeapon == null || weaponMuzzle == null)
        {
            Debug.LogError("Cannot fire: Weapon or muzzle is missing!");
            return;
        }

        if (equipedWeapon.projectilePrefab == null)
        {
            Debug.LogError("Cannot fire: Projectile prefab is missing!");
            return;
        }

        // Check ammunition
        if (equipedWeapon.currentAmmo <= 0)
        {
            GameManager.gameInstance.DisplayMessage("Out of Ammo!");
            Debug.Log("Out of Ammo!");
            return;
        }

        // Ray from camera center
        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        Vector3 targetPoint;

        // Find what the player is aiming at
        if (Physics.Raycast(ray, out RaycastHit hit, aimDistance, ~aimAimableLayers))
        {
            targetPoint = hit.point;
            Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.green, 1f);
        }
        else
        {
            targetPoint = ray.origin + ray.direction * aimDistance;
        }

        // Calculate direction from muzzle to target
        Vector3 shootDirection = targetPoint - weaponMuzzle.position;

        // Prevent zero direction
        if (shootDirection.sqrMagnitude < 0.001f)
        {
            Debug.LogWarning("Invalid projectile direction! Using camera forward.");

            shootDirection = playerCamera.transform.forward;
        }

        shootDirection.Normalize();

        // Spawn projectile
        GameObject projectile = Instantiate(
            equipedWeapon.projectilePrefab,
            weaponMuzzle.position,
            Quaternion.LookRotation(shootDirection)
        );

        // Initialize projectile
        Projectile projectileScript = projectile.GetComponent<Projectile>();

        if (projectileScript == null)
        {
            Debug.LogError("Projectile prefab is missing Projectile component!");
            Destroy(projectile);
            return;
        }

        projectileScript.Initialize(shootDirection, equipedWeapon.damage);

        // Consume ammunition
        equipedWeapon.currentAmmo--;

        // Apply recoil
        cameraController.AddRecoil(equipedWeapon.recoil);

        // Play weapon audio
        if (equipedWeapon.audio != null)
        {
            AudioManager.audioInstance.PlaySound(
                playerCamera.transform,
                equipedWeapon.audio,
                equipedWeapon.audioVolume
            );
        }

        Debug.Log("Ranged attack executed");
    }


    void reload()
    {

        if (equipedWeapon == null)
            return;
        int ammoAvailable = 0;
        if (equipedWeapon.weaponType == WeaponType.Ranged)
        {
            int ammoNeeded = equipedWeapon.magazineSize - equipedWeapon.currentAmmo;
            switch (equipedWeapon.ammoType)
            {
                case AmmoType.AssultAmmo:
                    ammoAvailable = AssultAmmo;
                    break;
                case AmmoType.ShotgunAmmo:
                    ammoAvailable = ShotgunAmmo;
                    break;
                case AmmoType.lightAmmo:
                    ammoAvailable = lightAmmo;
                    break;
                case AmmoType.Arrows:
                    ammoAvailable = Arrows;
                    break;
                case AmmoType.ThrowingKnives:
                    ammoAvailable = throwingKnives;
                    break;
                default:
                    ammoAvailable = 0;
                    break;
            }

            int ammoToReload = Mathf.Min(ammoNeeded, ammoAvailable);
            if (ammoToReload > 0)
            {
                equipedWeapon.currentAmmo += ammoToReload;
                reduceAmmoCount(equipedWeapon, ammoToReload);
                Debug.Log("Reloaded " + ammoToReload + " rounds. Current Ammo: " + equipedWeapon.currentAmmo);
            }
            else
            {
                Debug.Log("No ammo available to reload.");
            }
        }
    }

    IEnumerator ReloadTimmer()
    {
        yield return new WaitForSeconds(equipedWeapon.reloadTime);
        reload();
    }

    int GetAmmoType()
    {
        int ammoAvailable = 0;
        if (equipedWeapon.weaponType == WeaponType.Ranged)
        {
            switch (equipedWeapon.ammoType)
            {
                case AmmoType.AssultAmmo:
                    ammoAvailable = AssultAmmo;
                    break;
                case AmmoType.ShotgunAmmo:
                    ammoAvailable = ShotgunAmmo;
                    break;
                case AmmoType.lightAmmo:
                    ammoAvailable = lightAmmo;
                    break;
                case AmmoType.Arrows:
                    ammoAvailable = Arrows;
                    break;
                case AmmoType.ThrowingKnives:
                    ammoAvailable = throwingKnives;
                    break;
                default:
                    ammoAvailable = 0;
                    break;
            }
        }
        return ammoAvailable;
    }

    void UpdateAmmoUI()
    {
        if (equipedWeapon == null || equipedWeapon.ammoType == AmmoType.None)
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
                ammoInWeapon.text = equipedWeapon != null ? equipedWeapon.currentAmmo.ToString() : "0";
            }
            if (totalAmmo != null)
            {
                totalAmmo.text = GetAmmoType().ToString();
            }
        }
    }

    void reduceAmmoCount(Weapon weapon, int amount)
    {
        if (weapon.weaponType == WeaponType.Ranged)
        {
            switch (weapon.ammoType)
            {
                case AmmoType.AssultAmmo:
                    AssultAmmo -= amount;
                    break;
                case AmmoType.ShotgunAmmo:
                    ShotgunAmmo -= amount;
                    break;
                case AmmoType.lightAmmo:
                    lightAmmo -= amount;
                    break;
                case AmmoType.Arrows:
                    Arrows -= amount;
                    break;
                case AmmoType.ThrowingKnives:
                    throwingKnives -= amount;
                    break;
                default:
                    break;
            }
        }
    }

    public void AddAmmo(AmmoType ammoType, int amount)
    {
        switch (ammoType)
        {
            case AmmoType.AssultAmmo:
                AssultAmmo += amount;
                break;
            case AmmoType.ShotgunAmmo:
                ShotgunAmmo += amount;
                break;
            case AmmoType.lightAmmo:
                lightAmmo += amount;
                break;
            case AmmoType.Arrows:
                Arrows += amount;
                break;
            case AmmoType.ThrowingKnives:
                throwingKnives += amount;
                break;
            default:
                Debug.LogWarning("Unknown ammo type: " + ammoType);
                break;
        }
    }

    public void maxAmmo()
    {
        for (int i = 0; i < weapons.Count; i++)
        {
            weapons[i].currentAmmo = weapons[i].magazineSize;
        }
    }

    public void AddHealth(float amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
    }

    //Movement Code
    public void StopPlayerMovement()
    {
        currentSpeed = 0f;
    }

    public void ResumePlayerMovement()
    {
        currentSpeed = maxSpeed;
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
}
