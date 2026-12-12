using TMPro;
using UnityEngine;

public class PlayerUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TextMeshProUGUI ammoInWeapon;
    [SerializeField] private TextMeshProUGUI totalAmmo;
    [SerializeField] private TextMeshProUGUI Divider;
    [SerializeField] private TextMeshProUGUI Score;
    [SerializeField] UnityEngine.UI.Image crosshair;

    [SerializeField] Transform aimTarget;
    [SerializeField] float aimDistance = 100f;
    [SerializeField] LayerMask aimAimableLayers;

    Player player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        updateCrosshair();
        UpdateAmmoUI();
        UpdateScore();
    }

    void updateCrosshair()
    {
        if (crosshair != null)
        {
            Ray ray = new Ray(
           player.GetPlayerCamera().transform.position,
           player.GetPlayerCamera().transform.forward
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
        if (player.GetPlayerWeapons().GetWeapon() == null || player.GetPlayerWeapons().GetWeapon().ammoType == AmmoType.None)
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
                ammoInWeapon.text = player.GetPlayerWeapons().GetWeapon() != null ? player.GetPlayerWeapons().GetWeapon().currentAmmo.ToString() : "0";
            }
            if (totalAmmo != null)
            {
                totalAmmo.text = player.GetPlayerWeapons().GetAmmoType().ToString();
            }
        }
    }

    void UpdateScore()
    {
        if (Score != null)
        {
            Score.text = GameManager.gameInstance.GetScore().ToString();
        }
    }

    public void setPlayer(Player Player)
    {
        player = Player;
    }
}
