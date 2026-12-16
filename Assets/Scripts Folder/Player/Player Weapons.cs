using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapons : NetworkBehaviour
{
    Animator animator;
    Player player;

    [Header("Networking")]
    [SerializeField] private NetworkObject projectilePrefab;
    [SerializeField] private Transform muzzle;

    [Header("Player Weapons")]
    [SerializeField] List<Weapon> weapons;
    Weapon equipedWeapon;
    int MagSize = 0;
    int AmmoInMag = 0;
    float attackTimer;

    [Header("Aiming")]
    [SerializeField] Transform aimTarget;
    [SerializeField] float aimDistance = 100f;
    [SerializeField] LayerMask aimAimableLayers;
    Camera orginalCamera;
    //Ammo types
    public int AssultAmmo = 0;
    public int lightAmmo = 0;
    public int ShotgunAmmo = 0;
    public int Arrows = 0;
    public int throwingKnives = 0;

    private NetworkVariable<int> networkAmmo =
    new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private float serverNextFireTime;

    Transform weaponMuzzle;
    public bool toggleAim = false;
    bool canADS = true;

    [SerializeField] Transform weaponHolder;

    GameObject currentWeaponModel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        if (player == null)
        {
            Debug.LogError("Player reference is missing!");
            return;
        }

        if (player.GetPlayerCamera() == null)
        {
            Debug.LogError("Player camera is missing!");
            return;
        }

        if (player.GetCameraControler() == null)
        {
            Debug.LogError("Camera controller is missing!");
            return;
        }

     

        orginalCamera = player.GetPlayerCamera();
    }



    public void SetAnimator(Player player)
    {
      animator = player.GetAnimator();
    }

    public void setPlayer(Player Player)
    {
        player = Player;
    }
    // Update is called once per frame
    void Update()
    {
        attackTimer -= Time.deltaTime;
    }

    public void Weapon()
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
                Debug.Log("Switching weapon");
                switchWeapon();
            }

            if (Keyboard.current.zKey.wasPressedThisFrame)
            {
                UnequipWeapon();
            }

        }
        else
        {
            Debug.LogWarning("Keyboard input is not available.");
        }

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
                player.SetPlayerCamera(sights.weaponCamera);
                player.GetCameraControler().SetCamera(sights.weaponCamera);
                toggleAim = true;
            }
            else
            {
                sights.weaponCamera.gameObject.SetActive(false);
                player.SetPlayerCamera(orginalCamera);
                player.GetCameraControler().SetCamera(orginalCamera);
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

    public int GetNextWeaponIndex(int currentIndex)
    {
        if (weapons == null || weapons.Count <= 1)
            return -1;

        return (currentIndex + 1) % weapons.Count;
    }

    public void EquipWeaponAtIndex(int index)
    {
        if (index < 0 || index >= weapons.Count)
            return;

        EquipWeapon(weapons[index]);
    }

    void switchWeapon()
    {
        if (!IsOwner)
        {
            Debug.LogWarning("Only the owner can switch weapons.");
            return;
        }
        else
            player.RequestWeaponSwitchRpc();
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
        SetWeaponAnimator(weapon);


        player.GetPlayerKinimatics().adjustWeaponIK(currentWeaponModel);

        // Set ammo count
        MagSize = weapon.magazineSize;

        if (IsServer && IsSpawned)
        {
            networkAmmo.Value = weapon.magazineSize;
        }
    }

     public Weapon GetWeapon()
    {
        return equipedWeapon;
    }

    public GameObject GetWeaponModel()
    {
        return currentWeaponModel;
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

    void SetWeaponAnimator(Weapon weapon)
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
                    player.GetNetworkAnimator().SetTrigger("Attack");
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
                    player.GetNetworkAnimator().SetTrigger("Attack");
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
            //AudioManager.audioInstance.PlaySound(playerCamera.transform, equipedWeapon.audio, equipedWeapon.audioVolume);
        }

        foreach (Collider enemy in enemies)
        {
            if (enemy.TryGetComponent<Idamage>(out Idamage damageable))
            {
                damageable.takeDamage(equipedWeapon.damage, OwnerClientId);
            }
        }
    }

    public void RangedAttack()
    {
        if (!IsOwner || !IsSpawned)
            return;

        if (equipedWeapon == null || weaponMuzzle == null)
            return;

        if (equipedWeapon.weaponType != WeaponType.Ranged)
            return;

        if (networkAmmo.Value <= 0)
        {
            GameManager.gameInstance.DisplayMessage("Out of Ammo!");
            return;
        }

        // Get the point the player's camera is aiming at.
        Ray ray = new Ray(
            player.GetPlayerCamera().transform.position,
            player.GetPlayerCamera().transform.forward
        );

        Vector3 targetPoint;

        if (Physics.Raycast(ray, out RaycastHit hit,
            aimDistance, ~aimAimableLayers))
        {
            targetPoint = hit.point;
        }
        else
        {
            targetPoint = ray.origin + ray.direction * aimDistance;
        }

        // Request the server to fire.
        FireProjectileServerRpc(targetPoint);

        // Local visual and audio feedback.
        player.GetCameraControler().AddRecoil(equipedWeapon.recoil);

        if (equipedWeapon.audio != null)
        {
            AudioManager.audioInstance.PlaySound(
                player.GetPlayerCamera().transform,
                equipedWeapon.audio,
                equipedWeapon.audioVolume
            );
        }
    }

    [Rpc(SendTo.Server)]
    private void FireProjectileServerRpc(
    Vector3 targetPoint,
    RpcParams rpcParams = default)
    {
        // Make sure this is running on the server.
        if (!IsServer) return;

        // Make sure the player requesting the shot owns this object.
        if (rpcParams.Receive.SenderClientId != OwnerClientId) return;

        // Validate the equipped weapon.
        if (equipedWeapon == null || weaponMuzzle == null) return;

        if (equipedWeapon.weaponType != WeaponType.Ranged) return;

        // Validate ammunition.
        if (networkAmmo.Value <= 0) return;

        // Prevent firing faster than the weapon's attack rate.
        if (Time.time < serverNextFireTime) return;

        // Get the projectile prefab.
        GameObject projectilePrefab = equipedWeapon.projectilePrefab;

        if (projectilePrefab == null)
        {
            Debug.LogError("Weapon has no projectile prefab assigned!");
            return;
        }

        // Make sure the prefab has a NetworkObject.
        NetworkObject prefabNetworkObject =
            projectilePrefab.GetComponent<NetworkObject>();

        if (prefabNetworkObject == null)
        {
            Debug.LogError("Projectile prefab needs a NetworkObject!");
            return;
        }

        // Calculate projectile direction.
        Vector3 direction =
            (targetPoint - weaponMuzzle.position).normalized;

        if (direction.sqrMagnitude < 0.001f) return;

        // Instantiate the projectile on the server.
        GameObject projectile = Instantiate(
            projectilePrefab,
            weaponMuzzle.position,
            Quaternion.LookRotation(direction)
        );

        // Get the projectile script.
        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript == null)
        {
            Debug.LogError("Projectile prefab is missing its Projectile script!");
            Destroy(projectile);
            return;
        }

        // Identify this as a player projectile.
        projectileScript.PlayerProjectile = true;

        // Initialize damage, direction, and the player who fired it.
        projectileScript.Initialize(
            direction,
            equipedWeapon.damage,
            OwnerClientId
        );

        // Spawn the projectile across the network.
        NetworkObject spawnedBullet =
            projectile.GetComponent<NetworkObject>();

        spawnedBullet.Spawn();

        // Consume ammunition and apply the firing cooldown.
        networkAmmo.Value--;

        serverNextFireTime = Time.time + equipedWeapon.attackRate;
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

    public int GetAmmoType()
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
}
