using UnityEngine;

public class ShopProduct : Interactable
{
    private string productId;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()   // por suerte los nombres de
    {
        string[] parts = name.Split('_');
        productId = parts[0];
        promptMessage = "Comprar " + parts[1];
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    protected override void Interact()
    {
        Debug.Log("Comprar: " + productId);
    }

}
