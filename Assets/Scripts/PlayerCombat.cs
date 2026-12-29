using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Weapon currentWeapon;

    private bool isFiring;
    private bool isAiming;

    //timers to lerp between our firing positions
    private float hipFireTimer;
    private float aimFireTimer;
 
    private float nextTimeFire;
    public TrailRenderer bulletTrail;
    public GameObject hitEffect;

    public bool IsAiming { get => isAiming; set => isAiming = value; }
    public bool IsFiring { get => isFiring; set => isFiring = value; }

    private PlayerLook look;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        look = GetComponent<PlayerLook>();

    }

    // Update is called once per frame
    void Update()
    {

        if (currentWeapon != null)
        {
            if (IsAiming)
            {
                AimDownSights();
            }

            else
            {
                ReturnToHip();
            }

            if (!currentWeapon.automaticFire)

            {
                return;
            }

            if (IsFiring && Time.time >= nextTimeFire)
            {
                // Calculate the next time the weapon can fire based on its fire rate
                nextTimeFire = Time.time + 1f / currentWeapon.fireRate;
                Fire();
            }

        }

    }

    public void StartFiring()
    {
        if (currentWeapon != null)
        {
            if (!currentWeapon.automaticFire)
            {
                Fire();
            }

            else
            {
                IsFiring = true;
            }
        }

        IsFiring = true;
    }

    public void StopFiring()
    {
        IsFiring = false;
    }

    public void Fire()
    {
        Debug.Log("Pew Pew!");
        currentWeapon.StandardFire(look.cam, this);
    }

    public void AimDownSights()
    {
        Debug.Log("Aiming");
        look.SetSensitivity(0.05f, 0.05f);
        hipFireTimer = 0;
        aimFireTimer += Time.deltaTime;
        float p = aimFireTimer / 1; //gives a 0-> 1 value where 0 = 0% and 1 = 100%. 
        look.cam.fieldOfView = Mathf.Lerp(look.cam.fieldOfView, 30, p);
        currentWeapon.transform.localPosition = Vector3.Lerp(currentWeapon.transform.localPosition, currentWeapon.aimPosition, p);

        if (p > 1)
        {
            aimFireTimer = 0;
        }
    }

    public void ReturnToHip()
    {
        Debug.Log("HipFire");
        look.SetSensitivity(0.3f, 0.3f);
        aimFireTimer = 0;
        hipFireTimer += Time.deltaTime;
        float p = hipFireTimer / 1; //gives a 0-> 1 value where 0 = 0% and 1 = 100%. 
        look.cam.fieldOfView = Mathf.Lerp(look.cam.fieldOfView, 60, p);
        currentWeapon.transform.localPosition = Vector3.Lerp(currentWeapon.transform.localPosition, currentWeapon.hipPostion, p);

        if (p > 1)
        {
            hipFireTimer = 0;
        }
    }


}
