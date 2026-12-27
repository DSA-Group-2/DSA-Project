using UnityEngine;

public class WeaponPickup : Interactable
{
    public GameObject weaponPrefab;


    protected override void Interact()
    {
        //get a reference to the player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();

        //spawn the weapon in our player hands
        GameObject clone = Instantiate(weaponPrefab, Camera.main.transform);
        clone.transform.localRotation = Quaternion.identity; //clear out rotations
        Weapon weapon = clone.GetComponent<Weapon>();

        //connect to the current weapon
        if(playerCombat.enabled == false)
        {
            playerCombat.enabled = true;
        }

        playerCombat.currentWeapon = weapon;

        Destroy(gameObject); //destroy the pickup object
    }
}
