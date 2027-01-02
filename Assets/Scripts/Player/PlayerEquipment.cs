using UnityEngine;

public class PlayerEquipment : MonoBehaviour
{
    [Header("Objetos en la mano")]
    public GameObject swordInHand;
    public GameObject grenadeInHand;

    private Inventory inventory;
    private PlayerCombat combat;

    void Start()
    {
        inventory = GetComponent<Inventory>();
        combat = GetComponent<PlayerCombat>();
    }

    void Update()
    {
        if (inventory == null) return;

        string selected = inventory.SelectedItemId;

        bool swordEquipped = selected == "C1" && HasItem("C1");
        bool grenadeEquipped = selected == "B2" && HasItem("B2");

        swordInHand.SetActive(swordEquipped);
        grenadeInHand.SetActive(grenadeEquipped);

        // Mostrar u ocultar el arma que lleva el jugador
        if (combat != null && combat.currentWeapon != null)
        {
            combat.currentWeapon.gameObject.SetActive(
                !swordEquipped && !grenadeEquipped
            );
        }
    }

    private bool HasItem(string id)
    {
        foreach (Inventory.Item item in inventory.InventoryItems)
        {
            if (item.id == id && item.count > 0)
                return true;
        }

        return false;
    }
}