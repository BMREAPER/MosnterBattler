using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Rendering;

public enum WeaponType
{
    Melee,
    Ranged
}

public enum WeaponAnimationType
{
   None,
   Dagger,
   Axe,
   Sword,
   Bow,
   throwingKnife,
   Pistol
 

}

public enum AmmoType
{
    None,
    AssultAmmo,
    ShotgunAmmo,
    lightAmmo,
    Arrows,
    ThrowingKnives
}
public enum FireMode
{
    SemiAuto,
    Automatic
}

[CreateAssetMenu(fileName = "Weapon", menuName = "Scriptable Objects/Weapon")]
public class Weapon : ScriptableObject
{
    [Header("General")]
    public string weaponName;
    public string description;
    public WeaponType weaponType;
    public GameObject weaponModel;
    public GameObject weaponDrop;
    public WeaponAnimationType animationType;
    public bool hasShootingAnim = false;
    public Vector3 holdPositionOffset = Vector3.zero;
    public Vector3 holdRotationOffset = Vector3.zero;
    public Vector3 holdSize = Vector3.zero;
    public Camera weaponCamera;


    [Header("Audio")]
    public float audioVolume = 1f;
    public AudioClip audio;

    [Header("Stats")]
    public int damage = 10;
    public float attackRate = 1f;
    public float range = 2f;

    [Header("Visuals")]
    public GameObject weaponPrefab;

    [Header("Ranged Only")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 30f;
    public int magazineSize = 30;
    public int currentAmmo = 30;
    public float reloadTime = 2f;
    public Transform muzzleTransform;
    public FireMode fireMode = FireMode.SemiAuto;
    public AmmoType ammoType = AmmoType.None;
    public float recoil = 1f;

    [Header("Melee Only")]
    public float swingRadius = 1.5f;
    public float swingAngle = 90f;


}