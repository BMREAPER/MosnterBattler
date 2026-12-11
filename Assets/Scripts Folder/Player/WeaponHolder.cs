using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    [Header("Hand Positions")]
    public Transform rightHandGrip;
    public Transform leftHandGrip;

    [Header("Elbow Hints")]
    public Transform rightElbowHint;
    public Transform leftElbowHint;

    [Header("Weapon Components")]
    public Transform muzzlePoint;
    public Camera weaponCamera;
 
}
