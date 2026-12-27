using UnityEngine;
using TMPro;

public class VendingMachine : Interactable
{
    public TextMeshProUGUI coinsText;
    public float coins = 10f;   // de prueba, luego vendrá de la API

    private bool isOpen;        // compra activa si true
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        promptMessage = "Comprar";
        SetOpen(false);
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(Camera.main.transform.position, transform.position);
        if (isOpen && distance > 7f)            // se cierra la compra cuando te alejas
            SetOpen(false);
    }

    protected override void Interact()
    {
        SetOpen(true);
    }

    void SetOpen(bool open)
    {
        isOpen = open;
        coinsText.gameObject.SetActive(open);
        coinsText.text = "Monedas: " + coins;
        gameObject.layer = LayerMask.NameToLayer(open ? "Default" : "Interactable");            // hay que cambiar la layer a default pk si no la maq. tapa los productos
        foreach (ShopProduct p in transform.parent.GetComponentsInChildren<ShopProduct>())
            p.GetComponent<Collider>().enabled = open;          // a cada objeto le enciendo el collider si nos ponemos a comprar
    }
}
