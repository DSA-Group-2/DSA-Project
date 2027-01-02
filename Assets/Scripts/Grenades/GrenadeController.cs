using UnityEngine;
using UnityEngine.InputSystem;

public class GrenadeController : MonoBehaviour
{
    public GameObject grenadePrefab;
    public Camera playerCamera;

    public float throwForce = 15f;
    public float upwardForce = 3f;

    public bool testMode = false;

    private InputManager input;
    private Inventory inventory;

    void Start()
    {
        input = GetComponent<InputManager>();
        inventory = GetComponent<Inventory>();
    }

    void Update()
    {
        if (input != null && !input.enabled)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.gKey.wasPressedThisFrame)
        {
            ThrowGrenade();
        }
    }

    public void ThrowGrenade()
    {
        if (grenadePrefab == null || playerCamera == null ||
            inventory == null)
            return;

        if (grenadePrefab.GetComponent<Rigidbody>() == null)
            return;

        if (inventory.SelectedItemId != "B2")
        {
            Debug.Log("Selecciona primero una granada");
            return;
        }

        if (!inventory.Remove("B2", !testMode))
        {
            Debug.Log("No tienes granadas disponibles");
            return;
        }

        Vector3 spawnPosition =
            playerCamera.transform.position +
            playerCamera.transform.forward * 0.8f;

        GameObject grenade = Instantiate(
            grenadePrefab,
            spawnPosition,
            Quaternion.identity
        );

        Rigidbody rb = grenade.GetComponent<Rigidbody>();

        Vector3 direction =
            playerCamera.transform.forward * throwForce +
            Vector3.up * upwardForce;

        rb.AddForce(direction, ForceMode.VelocityChange);

        Debug.Log("Granada lanzada y descontada");
    }
}